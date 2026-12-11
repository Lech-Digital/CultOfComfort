using System;

namespace CultOfComfort.Client
{
    /// <summary>
    /// When to ask for a Google Play review (2026-12-11, as in Coo): only back in the village after a won Night or a
    /// cleared Pilgrims' stage that the village confirmed, from the third such win on, at most once per version and
    /// never within 90 days of the last ask. Play also limits how often its dialog really shows, and never says whether
    /// it did. No "do you like the game?" question before it (Play forbids filtering by sentiment) and no reward for a
    /// review. Pure: tested without Unity.
    /// </summary>
    public static class ReviewPolicy
    {
        public const int MinimumWins = 3;

        public static readonly TimeSpan BetweenAsks = TimeSpan.FromDays(90);

        /// <param name="wins">Won Nights and cleared Pilgrims' stages so far, this one included.</param>
        /// <param name="versionCode">This copy's version code.</param>
        /// <param name="lastAskedVersion">The version code that last asked, or null if never.</param>
        /// <param name="lastAsked">When it last asked, or null if never.</param>
        public static bool ShouldAsk(int wins, long versionCode, long? lastAskedVersion, DateTimeOffset? lastAsked, DateTimeOffset now) =>
            wins >= MinimumWins
            && lastAskedVersion != versionCode
            // A clock that went backwards (now before the last ask) waits too, rather than asking again early.
            && (lastAsked == null || (now >= lastAsked.Value && now - lastAsked.Value >= BetweenAsks));
    }
}
