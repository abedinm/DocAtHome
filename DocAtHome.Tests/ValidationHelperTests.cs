using Xunit;

namespace DocAtHome.Tests
{
    public class ValidationHelperTests
    {
        [Theory]
        [InlineData("arif@gmail.com")]
        [InlineData("  admin@docathome.com  ")]   // surrounding spaces are trimmed
        [InlineData("first.last+tag@example.co.uk")]
        public void IsValidEmail_accepts_real_addresses(string email) =>
            Assert.True(ValidationHelper.IsValidEmail(email));

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("arifgmail.com")]
        [InlineData("arif@")]
        [InlineData("@gmail.com")]
        [InlineData("Arif <arif@gmail.com>")]     // MailAddress parses a display name; a login email must not have one
        public void IsValidEmail_rejects_malformed_input(string email) =>
            Assert.False(ValidationHelper.IsValidEmail(email));

        [Theory]
        [InlineData(null, 0)]
        [InlineData("", 0)]
        [InlineData("abc12", 1)]          // 5 chars: below the minimum
        [InlineData("abcdef", 1)]         // minimum length, nothing else
        [InlineData("abcdef1", 2)]        // + digit
        [InlineData("Abcdef1", 3)]        // + mixed case
        [InlineData("Abcdef1!", 4)]       // + symbol
        [InlineData("Abcdefghij1!", 4)]   // capped at 4
        public void PasswordStrength_scores_each_rule(string password, int expected) =>
            Assert.Equal(expected, ValidationHelper.PasswordStrength(password));

        [Theory]
        [InlineData("abcdef", false)]
        [InlineData("abcdef1", true)]
        [InlineData("Patient@1234", true)]
        public void IsStrongEnough_needs_one_rule_beyond_length(string password, bool expected) =>
            Assert.Equal(expected, ValidationHelper.IsStrongEnough(password));

        [Theory]
        [InlineData("4111111111111111")]   // Visa test number
        [InlineData("5555555555554444")]   // Mastercard test number
        [InlineData("79927398713")]        // the textbook Luhn example
        public void IsValidLuhn_accepts_valid_numbers(string digits) =>
            Assert.True(ValidationHelper.IsValidLuhn(digits));

        [Theory]
        [InlineData("4111111111111112")]
        [InlineData("79927398710")]
        [InlineData("4111 1111 1111 1111")]  // spaces are not digits
        [InlineData("41111111111a1111")]
        [InlineData("")]
        [InlineData(null)]
        public void IsValidLuhn_rejects_invalid_numbers(string digits) =>
            Assert.False(ValidationHelper.IsValidLuhn(digits));
    }
}
