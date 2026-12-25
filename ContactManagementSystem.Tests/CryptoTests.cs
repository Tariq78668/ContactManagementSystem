using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ContactManagementSystem.Tests
{
    [TestClass]
    public class CryptoTests
    {
        // SHA-256 of "secret1" in base64, the way accounts were stored before.
        private const string LegacyHash = "WxFhjC5EAnh30M0JIe0Wa58Xb1BYf8kedTTdKUbbd9Y=";

        [TestMethod]
        public void HashPassword_CanBeVerified()
        {
            var hash = Crypto.HashPassword("secret1");

            Assert.IsTrue(Crypto.VerifyPassword("secret1", hash));
            Assert.IsFalse(Crypto.VerifyPassword("Secret1", hash));
            Assert.IsFalse(Crypto.NeedsUpgrade(hash));
        }

        [TestMethod]
        public void HashPassword_IsDifferentEveryTime()
        {
            Assert.AreNotEqual(Crypto.HashPassword("secret1"), Crypto.HashPassword("secret1"));
        }

        [TestMethod]
        public void OldHashes_StillWorkAndAreMarkedForUpgrade()
        {
            Assert.IsTrue(Crypto.VerifyPassword("secret1", LegacyHash));
            Assert.IsFalse(Crypto.VerifyPassword("secret2", LegacyHash));
            Assert.IsTrue(Crypto.NeedsUpgrade(LegacyHash));
        }

        [TestMethod]
        [DataRow(null, "PBKDF2$1$AA==$AA==")]
        [DataRow("", "PBKDF2$1$AA==$AA==")]
        [DataRow("secret1", null)]
        [DataRow("secret1", "")]
        [DataRow("secret1", "PBKDF2$broken")]
        public void VerifyPassword_RefusesMissingOrBrokenValues(string password, string storedHash)
        {
            Assert.IsFalse(Crypto.VerifyPassword(password, storedHash));
        }
    }
}
