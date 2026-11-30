using System;
using Xunit;

namespace DocAtHome.Tests
{
    public class OtpServiceTests
    {
        private static string NewEmail() => Guid.NewGuid().ToString("N") + "@test.local";

        [Fact]
        public void Code_is_six_digits()
        {
            for (int i = 0; i < 200; i++)
            {
                string code = OtpService.Generate(NewEmail());
                Assert.Equal(6, code.Length);
                Assert.InRange(int.Parse(code), 100000, 999999);
            }
        }

        [Fact]
        public void Correct_code_verifies_exactly_once()
        {
            string email = NewEmail();
            string code = OtpService.Generate(email);
            Assert.True(OtpService.HasPending(email));
            Assert.True(OtpService.Verify(email, " " + code + " "));
            Assert.False(OtpService.HasPending(email));
            Assert.False(OtpService.Verify(email, code));
        }

        [Fact]
        public void Wrong_code_fails_and_the_real_one_still_works()
        {
            string email = NewEmail();
            string code = OtpService.Generate(email);
            string wrong = code == "123456" ? "654321" : "123456";
            Assert.False(OtpService.Verify(email, wrong));
            Assert.True(OtpService.Verify(email, code));
        }

        [Fact]
        public void A_new_code_replaces_the_old_one()
        {
            string email = NewEmail();
            string first = OtpService.Generate(email);
            string second;
            do { second = OtpService.Generate(email); } while (second == first);
            Assert.False(OtpService.Verify(email, first));
            Assert.True(OtpService.Verify(email, second));
        }

        [Fact]
        public void Code_for_another_email_is_rejected()
        {
            string code = OtpService.Generate(NewEmail());
            Assert.False(OtpService.Verify(NewEmail(), code));
        }
    }
}
