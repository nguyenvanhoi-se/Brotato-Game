"""Real-player transport validation; results are separate from game coverage."""
from pathlib import Path
import json
import sys

root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'E2E'))
from game import Game
from driver import By, CommandError

out=root/'.e2e/reports/independent-20261027-protocol'
out.mkdir(parents=True,exist_ok=False)
context=json.loads((root/'.e2e/reports/independent-20261027-regression/context.json').read_text(encoding='utf-8'))
game=Game(context,out)
checks=[]
def rejects(label, operation):
    try:
        operation()
    except CommandError as exc:
        checks.append(dict(check=label,observed_error=str(exc)))
    else:
        raise AssertionError('Expected command rejection: '+label)
try:
    game.start()
    original_token=game.driver.token
    game.driver.token='incorrect-test-token-000000000000000000'
    try:
        rejects('invalid token',lambda:game.driver.command('scene'))
    finally:
        game.driver.token=original_token
    assert game.driver.get_current_scene()=='SampleScene'
    checks.append(dict(check='connection recovers after rejected auth',actual_scene='SampleScene'))
    rejects('unknown command',lambda:game.driver.command('not-a-command'))
    outside=root/'.e2e/protocol-must-not-be-written.png'
    assert not outside.exists()
    rejects('screenshot path escape',lambda:game.driver.command('screenshot',path=str(outside)))
    assert not outside.exists()
    rejects('invalid input key',lambda:game.driver.press_key('NotARealKey'))
    game.driver.press_key('W',duration=.1)
    game.healthy()
    checks.append(dict(check='real Input System key command completed without runtime errors',note='No player exists in SampleScene; movement is not claimed.'))
    rejects('missing UI target',lambda:game.driver.click(By.NAME,'NoSuchButton'))
    rejects('non-build scene',lambda:game.driver.load_scene('NoSuchScene'))
    assert game.driver.get_current_scene()=='SampleScene'
    game.screenshot('protocol.png')
    rejects('stale screenshot cannot be reused',lambda:game.driver.get_png_screenshot(str(out/'protocol.png')))
    game.healthy()
finally:
    game.stop()
    (out/'checks.json').write_text(json.dumps(dict(checks=checks,game_e2e_cases=0),ensure_ascii=False,indent=2),encoding='utf-8')
print('Real player protocol checks completed:',len(checks))
