using System;
using Xunit;

namespace DocAtHome.Tests
{
    public class LoginAttemptTrackerTests
    {
        // The tracker is static, so every test uses its own address.
        private static string NewEmail() => Guid.NewGuid().ToString("N") + "@test.local";

        [Fact]
        public void Fresh_account_is_unlocked_with_five_attempts()
        {
            string email = NewEmail();
            Assert.False(LoginAttemptTracker.IsLocked(email));
            Assert.Equal(5, LoginAttemptTracker.AttemptsRemaining(email));
            Assert.Equal(TimeSpan.Zero, LoginAttemptTracker.LockRemaining(email));
        }

        [Fact]
        public void Four_failures_count_down_but_do_not_lock()
        {
            string email = NewEmail();
            for (int i = 0; i < 4; i++) LoginAttemptTracker.RecordFailure(email);
            Assert.Equal(1, LoginAttemptTracker.AttemptsRemaining(email));
            Assert.False(LoginAttemptTracker.IsLocked(email));
        }

        [Fact]
        public void Fifth_failure_locks_for_fifteen_minutes()
        {
            string email = NewEmail();
            for (int i = 0; i < 5; i++) LoginAttemptTracker.RecordFailure(email);
            Assert.True(LoginAttemptTracker.IsLocked(email));
            Assert.Equal(0, LoginAttemptTracker.AttemptsRemaining(email));
            Assert.InRange(LoginAttemptTracker.LockRemaining(email).TotalMinutes, 14.9, 15.0);
        }

        [Fact]
        public void Login_form_sequence_locks_on_the_fifth_wrong_password()
        {
            // LoginForm asks IsLocked() before every attempt, then records the failure.
            // IsLocked() used to clear the counter whenever the account was not locked,
            // so the count never passed 1 and the lockout could never trigger.
            string email = NewEmail();
            for (int attempt = 1; attempt <= 5; attempt++)
            {
                Assert.False(LoginAttemptTracker.IsLocked(email), "locked before attempt " + attempt);
                LoginAttemptTracker.RecordFailure(email);
                Assert.Equal(5 - attempt, LoginAttemptTracker.AttemptsRemaining(email));
            }
            Assert.True(LoginAttemptTracker.IsLocked(email));
        }

        [Fact]
        public void Lock_is_per_email_and_ignores_case()
        {
            string email = NewEmail();
            for (int i = 0; i < 5; i++) LoginAttemptTracker.RecordFailure(email);
            Assert.True(LoginAttemptTracker.IsLocked(email.ToUpperInvariant()));
            Assert.False(LoginAttemptTracker.IsLocked(NewEmail()));
        }

        [Fact]
        public void Success_resets_the_counter()
        {
            string email = NewEmail();
            for (int i = 0; i < 3; i++) LoginAttemptTracker.RecordFailure(email);
            LoginAttemptTracker.RecordSuccess(email);
            Assert.Equal(5, LoginAttemptTracker.AttemptsRemaining(email));
        }
    }
}
