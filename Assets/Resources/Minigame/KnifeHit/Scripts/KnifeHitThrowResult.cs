using UnityEngine;

namespace MiniGames.KnifeHit
{
    public enum KnifeHitOutcome
    {
        SuccessfulHit,
        KnifeCollision,
        MissOrOutOfBounds
    }

    public readonly struct KnifeHitThrowResult
    {
        public KnifeHitOutcome Outcome { get; }
        public int ProjectileInstanceId { get; }
        public Vector2 TargetLocalContactPoint { get; }
        public int RemainingKnives { get; }

        public KnifeHitThrowResult(KnifeHitOutcome outcome, int projectileInstanceId,
            Vector2 targetLocalContactPoint, int remainingKnives)
        {
            Outcome = outcome;
            ProjectileInstanceId = projectileInstanceId;
            TargetLocalContactPoint = targetLocalContactPoint;
            RemainingKnives = remainingKnives;
        }
    }
}
