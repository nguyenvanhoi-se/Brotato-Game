namespace MiniGames.KnifeHit
{
    public enum KnifeHitRunOutcome
    {
        Victory,
        Defeat
    }

    public readonly struct KnifeHitRunResult
    {
        public KnifeHitRunOutcome Outcome { get; }
        public int SuccessfulThrowCount { get; }
        public int RequiredThrowCount { get; }
        public int RemainingThrowCount { get; }
        public float DurationSeconds { get; }

        public KnifeHitRunResult(KnifeHitRunOutcome outcome, int successfulThrowCount,
            int requiredThrowCount, int remainingThrowCount, float durationSeconds)
        {
            Outcome = outcome;
            SuccessfulThrowCount = successfulThrowCount;
            RequiredThrowCount = requiredThrowCount;
            RemainingThrowCount = remainingThrowCount;
            DurationSeconds = durationSeconds;
        }
    }
}
