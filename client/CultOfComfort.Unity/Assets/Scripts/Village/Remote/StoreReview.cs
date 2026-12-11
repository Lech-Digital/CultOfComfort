using System;
using System.Threading.Tasks;
using UnityEngine;

namespace CultOfComfort.Client
{
    /// <summary>
    /// Google Play's in-app review (2026-12-11, as in Coo), at the moments <see cref="ReviewPolicy"/> allows: back in the
    /// village after a won Night or a cleared Pilgrims' stage. Play draws its own dialog (or quietly doesn't); the game
    /// asks nothing before it and offers nothing for a review. Android only; every failure is silent.
    /// </summary>
    public static class StoreReview
    {
        private const string Bridge = "com.lechdigital.cultofcomfort.review.ReviewBridge";
        private const string WinsKey = "review.wins";
        private const string LastAskedVersionKey = "review.last_asked_version";
        private const string LastAskedAtKey = "review.last_asked_at";

        private static bool _asking;

        /// <summary>Counts a win the village confirmed; <see cref="AskIfEarned"/> asks later, once the player is back in the village.</summary>
        public static void RecordWin()
        {
            PlayerPrefs.SetInt(WinsKey, PlayerPrefs.GetInt(WinsKey, 0) + 1);
            PlayerPrefs.Save();
        }

        /// <summary>Asks Play for its review dialog if the policy allows it now. Call only at a calm moment in the village.</summary>
        public static async void AskIfEarned()
        {
            if (!AppUpdates.Supported || _asking)
            {
                return;
            }

            _asking = true;
            try
            {
                var now = DateTimeOffset.UtcNow;
                var version = AppUpdates.VersionCode();
                var lastVersion = long.TryParse(PlayerPrefs.GetString(LastAskedVersionKey, string.Empty), out var v) ? v : (long?)null;
                var lastTicks = long.TryParse(PlayerPrefs.GetString(LastAskedAtKey, string.Empty), out var t) ? t : 0L;
                var lastAsked = lastTicks > 0 ? new DateTimeOffset(lastTicks, TimeSpan.Zero) : (DateTimeOffset?)null;
                if (!ReviewPolicy.ShouldAsk(PlayerPrefs.GetInt(WinsKey, 0), version, lastVersion, lastAsked, now))
                {
                    return;
                }

                // Counted before Play is asked: Play may decide not to show its dialog, and it never says.
                PlayerPrefs.SetString(LastAskedVersionKey, version.ToString());
                PlayerPrefs.SetString(LastAskedAtKey, now.UtcTicks.ToString());
                PlayerPrefs.Save();

                await Task.Delay(TimeSpan.FromSeconds(2)); // after the Dawn toast, not on top of the card closing
                using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var bridge = new AndroidJavaClass(Bridge))
                {
                    bridge.CallStatic("launch", activity);
                }
            }
            catch (Exception e)
            {
                Debug.Log($"[CoC] Review prompt failed: {e.Message}"); // never breaks the game
            }
            finally
            {
                _asking = false;
            }
        }
    }
}
