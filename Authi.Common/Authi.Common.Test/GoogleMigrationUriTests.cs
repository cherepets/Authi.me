using Authi.Common.Client;

namespace Authi.Common.Test
{
    [TestClass]
    public class GoogleMigrationUriTests
    {
        [TestMethod]
        public void TryParseValidUriReturnsTrue()
        {
            var uri = "otpauth-migration://offline?data=CjEKCkhlbGxvId6tvu8SGEV4YW1wbGU6YWxpY2VAZ29vZ2xlLmNvbRoHRXhhbXBsZTAC";
            Assert.IsTrue(GoogleMigrationUri.TryParse(uri, out var migration));
            Assert.HasCount(1, migration.Items);

            var otpauth = migration.Items[0];
            Assert.AreEqual("Example", otpauth.Issuer);
            Assert.AreEqual("alice@google.com", otpauth.Account);
            Assert.AreEqual("JBSWY3DPEHPK3PXP", otpauth.Secret);
            Assert.IsNull(otpauth.Algorithm);
            Assert.IsNull(otpauth.Digits);
            Assert.IsNull(otpauth.Period);
        }

        [TestMethod]
        public void TryParseMultipleAccountsWithAdvancedParametersReturnsTrue()
        {
            var uri = "otpauth-migration://offline?data=Ci0KCkhlbGxvId6tvu8SEGFsaWNlQGdvb2dsZS5jb20aB0V4YW1wbGUgASgBMAIKHgoKSGVsbG8h3q2%2B7xIDYm9iGgVPdGhlciACKAIwAhABGAEgACi5YA%3D%3D";
            Assert.IsTrue(GoogleMigrationUri.TryParse(uri, out var migration));
            Assert.HasCount(2, migration.Items);
            Assert.AreEqual("Example", migration.Items[0].Issuer);
            Assert.AreEqual("alice@google.com", migration.Items[0].Account);

            var otpauth = migration.Items[1];
            Assert.AreEqual("Other", otpauth.Issuer);
            Assert.AreEqual("bob", otpauth.Account);
            Assert.AreEqual("SHA256", otpauth.Algorithm);
            Assert.AreEqual(8, otpauth.Digits);
        }

        [TestMethod]
        public void TryParseRawPlusInDataReturnsTrue()
        {
            var uri = "otpauth-migration://offline?data=CiIKCo/7776Pj4+Pj48SBWFsaWNlGgdFeGFtcGxlIAEoATAC";
            Assert.IsTrue(GoogleMigrationUri.TryParse(uri, out var migration));
            Assert.AreEqual("R7567PUPR6HY7D4P", migration.Items[0].Secret);
        }

        [TestMethod]
        public void TryParseUnsupportedAccountsAreSkipped()
        {
            var uri = "otpauth-migration://offline?data=CiIKCkhlbGxvId6tvu8SBWFsaWNlGgdFeGFtcGxlIAEoATACChsKCkhlbGxvId6tvu8SAWgaBEhvdHAgASgBMAEKGgoKSGVsbG8h3q2%2B7xIBbRoDTWQ1IAQoATACEAEYASAAKLlg";
            Assert.IsTrue(GoogleMigrationUri.TryParse(uri, out var migration));
            Assert.HasCount(1, migration.Items);
            Assert.AreEqual("Example", migration.Items[0].Issuer);
        }

        [TestMethod]
        public void TryParseNoIssuerWithLabelIssuerReturnsTrue()
        {
            var uri = "otpauth-migration://offline?data=CiEKCkhlbGxvId6tvu8SDUV4YW1wbGU6YWxpY2UgASgBMAIQARgBIAAouWA%3D";
            Assert.IsTrue(GoogleMigrationUri.TryParse(uri, out var migration));
            Assert.AreEqual("Example", migration.Items[0].Issuer);
            Assert.AreEqual("alice", migration.Items[0].Account);
        }

        [TestMethod]
        public void TryParseNoIssuerReturnsNameAsIssuer()
        {
            var uri = "otpauth-migration://offline?data=ChkKCkhlbGxvId6tvu8SBWFsaWNlIAEoATACEAEYASAAKLlg";
            Assert.IsTrue(GoogleMigrationUri.TryParse(uri, out var migration));
            Assert.AreEqual("alice", migration.Items[0].Issuer);
            Assert.IsNull(migration.Items[0].Account);
        }

        [TestMethod]
        [DataRow("failure")]
        [DataRow("")]
        [DataRow("otpauth://totp/Issuer?secret=Secret")]
        [DataRow("otpauth-migration://offline")]
        [DataRow("otpauth-migration://offline?data=not-base64!")]
        [DataRow("otpauth-migration://offline?data=CgUKAw%3D%3D")]
        public void TryParseInvalidReturnsFalse(string uri)
        {
            Assert.IsFalse(GoogleMigrationUri.TryParse(uri, out _));
        }
    }
}
