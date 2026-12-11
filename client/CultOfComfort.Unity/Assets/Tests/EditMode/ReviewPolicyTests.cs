using System;
using NUnit.Framework;

namespace CultOfComfort.Client.Tests
{
    /// <summary>When the game asks for a Play review (2026-12-11).</summary>
    public class ReviewPolicyTests
    {
        private const long Version = 5;
        private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 11, 18, 0, 0, TimeSpan.Zero);

        [Test]
        public void ShouldAsk_ThirdWinNeverAsked_Asks()
        {
            // Act & Assert
            Assert.IsTrue(ReviewPolicy.ShouldAsk(3, Version, null, null, Now));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void ShouldAsk_BeforeTheThirdWin_DoesNotAsk(int wins)
        {
            // Act & Assert — the first Nights are too early to ask.
            Assert.IsFalse(ReviewPolicy.ShouldAsk(wins, Version, null, null, Now));
        }

        [Test]
        public void ShouldAsk_ThisVersionAlreadyAsked_NeverAsksAgain()
        {
            // Act & Assert — even long after, the same version asks once.
            Assert.IsFalse(ReviewPolicy.ShouldAsk(20, Version, Version, Now.AddDays(-200), Now));
        }

        [Test]
        public void ShouldAsk_NewVersionWithinTheCoolDown_DoesNotAsk()
        {
            // Act & Assert
            Assert.IsFalse(ReviewPolicy.ShouldAsk(20, Version, Version - 1, Now.AddDays(-89), Now));
        }

        [Test]
        public void ShouldAsk_NewVersionAfterTheCoolDown_Asks()
        {
            // Act & Assert
            Assert.IsTrue(ReviewPolicy.ShouldAsk(20, Version, Version - 1, Now - ReviewPolicy.BetweenAsks, Now));
        }

        [Test]
        public void ShouldAsk_ClockWentBackBeforeTheLastAsk_DoesNotAsk()
        {
            // Act & Assert
            Assert.IsFalse(ReviewPolicy.ShouldAsk(20, Version, Version - 1, Now.AddDays(30), Now));
        }
    }
}
