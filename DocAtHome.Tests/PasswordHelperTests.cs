using Xunit;

namespace DocAtHome.Tests
{
    public class PasswordHelperTests
    {
        [Fact]
        public void Hash_is_not_the_password_and_fits_the_column()
        {
            string stored = PasswordHelper.Hash("Patient@1234");
            Assert.DoesNotContain("Patient@1234", stored);
            Assert.StartsWith("v1$100000$", stored);
            Assert.True(stored.Length <= 100, "Password columns are VARCHAR(100); length was " + stored.Length);
        }

        [Fact]
        public void Same_password_hashes_differently_each_time()
        {
            Assert.NotEqual(PasswordHelper.Hash("abcdef1"), PasswordHelper.Hash("abcdef1"));
        }

        [Fact]
        public void Verify_accepts_the_right_password_and_rejects_others()
        {
            string stored = PasswordHelper.Hash("Doctor@1234");
            Assert.True(PasswordHelper.Verify("Doctor@1234", stored));
            Assert.False(PasswordHelper.Verify("doctor@1234", stored));
            Assert.False(PasswordHelper.Verify("", stored));
            Assert.False(PasswordHelper.Verify(null, stored));
        }

        [Fact]
        public void Verify_still_accepts_a_legacy_plain_text_row()
        {
            Assert.True(PasswordHelper.Verify("Admin@1234", "Admin@1234"));
            Assert.False(PasswordHelper.Verify("Admin@12345", "Admin@1234"));
            Assert.False(PasswordHelper.Verify("Admin@123", "Admin@1234"));
            Assert.False(PasswordHelper.Verify("Admin@1234", null));
        }

        [Fact]
        public void Hash_of_a_hash_is_not_accepted_as_the_password()
        {
            // Someone who reads the column must not be able to log in with it.
            string stored = PasswordHelper.Hash("Nurse@1234");
            Assert.False(PasswordHelper.Verify(stored, stored));
        }

        [Fact]
        public void Plain_text_that_only_looks_like_a_hash_is_treated_as_plain_text()
        {
            Assert.True(PasswordHelper.Verify("v1$abc$def", "v1$abc$def"));
            Assert.True(PasswordHelper.NeedsRehash("v1$abc$def"));
        }

        [Fact]
        public void NeedsRehash_is_true_for_plain_text_and_old_iteration_counts_only()
        {
            Assert.True(PasswordHelper.NeedsRehash("Admin@1234"));
            Assert.True(PasswordHelper.NeedsRehash(null));
            Assert.True(PasswordHelper.NeedsRehash(PasswordHelper.Hash("x1y2z3", 1000)));
            Assert.False(PasswordHelper.NeedsRehash(PasswordHelper.Hash("x1y2z3")));
        }

        [Fact]
        public void A_hash_made_with_fewer_iterations_still_verifies()
        {
            string old = PasswordHelper.Hash("x1y2z3", 1000);
            Assert.True(PasswordHelper.Verify("x1y2z3", old));
        }
    }
}
