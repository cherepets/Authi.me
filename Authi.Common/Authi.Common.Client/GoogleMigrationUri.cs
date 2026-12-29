using Google.Protobuf;
using OtpNet;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web;

namespace Authi.Common.Client
{
    public class GoogleMigrationUri(IReadOnlyList<OtpauthUri> items)
    {
        public IReadOnlyList<OtpauthUri> Items { get; } = items;

        public static bool TryParse(string uriString, [NotNullWhen(true)] out GoogleMigrationUri? migration)
        {
            migration = null;

            try
            {
                var uri = new Uri(uriString);
                if (uri.Scheme != "otpauth-migration")
                {
                    return false;
                }

                var data = HttpUtility.ParseQueryString(uri.Query)["data"]?.Replace(' ', '+');
                if (string.IsNullOrEmpty(data))
                {
                    return false;
                }

                if (data.Length % 4 != 0)
                {
                    data = data.PadRight(data.Length + 4 - data.Length % 4, '=');
                }

                var items = new List<OtpauthUri>();

                var input = new CodedInputStream(Convert.FromBase64String(data));
                uint tag;
                while ((tag = input.ReadTag()) != 0)
                {
                    if (WireFormat.GetTagFieldNumber(tag) == 1 && WireFormat.GetTagWireType(tag) == WireFormat.WireType.LengthDelimited)
                    {
                        if (TryParseOtpParameters(input.ReadBytes(), out var otpauth))
                        {
                            items.Add(otpauth);
                        }
                    }
                    else
                    {
                        input.SkipLastField();
                    }
                }

                if (items.Count == 0)
                {
                    return false;
                }

                migration = new GoogleMigrationUri(items);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool TryParseOtpParameters(ByteString bytes, [NotNullWhen(true)] out OtpauthUri? otpauth)
        {
            otpauth = null;

            byte[]? secretBase32 = null;
            var name = string.Empty;
            var issuer = string.Empty;
            var algorithmId = 0;
            var digitsId = 0;
            var type = 0;

            var input = bytes.CreateCodedInput();
            uint tag;
            while ((tag = input.ReadTag()) != 0)
            {
                var wireType = WireFormat.GetTagWireType(tag);
                switch (WireFormat.GetTagFieldNumber(tag))
                {
                    case Fields.Secret when wireType == WireFormat.WireType.LengthDelimited:
                        secretBase32 = input.ReadBytes().ToByteArray();
                        break;
                    case Fields.Name when wireType == WireFormat.WireType.LengthDelimited:
                        name = input.ReadString();
                        break;
                    case Fields.Issuer when wireType == WireFormat.WireType.LengthDelimited:
                        issuer = input.ReadString();
                        break;
                    case Fields.Algorithm when wireType == WireFormat.WireType.Varint:
                        algorithmId = input.ReadEnum();
                        break;
                    case Fields.Digits when wireType == WireFormat.WireType.Varint:
                        digitsId = input.ReadEnum();
                        break;
                    case Fields.Type when wireType == WireFormat.WireType.Varint:
                        type = input.ReadEnum();
                        break;
                    default:
                        input.SkipLastField();
                        break;
                }
            }

            if (type != Types.Unspecified && type != Types.Totp)
            {
                return false;
            }

            string? algorithm;
            switch (algorithmId)
            {
                case Algorithms.Unspecified:
                case Algorithms.Sha1:
                    algorithm = null;
                    break;
                case Algorithms.Sha256:
                    algorithm = Client.Algorithms.Sha256;
                    break;
                case Algorithms.Sha512:
                    algorithm = Client.Algorithms.Sha512;
                    break;
                default:
                    return false;
            }

            int? digits;
            switch (digitsId)
            {
                case Digits.Unspecified:
                case Digits.Six:
                    digits = null;
                    break;
                case Digits.Eight:
                    digits = 8;
                    break;
                default:
                    return false;
            }

            if (secretBase32 == null || secretBase32.Length == 0)
            {
                return false;
            }

            var labelIssuer = string.Empty;
            var account = name.Trim();
            var colonIndex = account.IndexOf(':');
            if (colonIndex >= 0)
            {
                labelIssuer = account[..colonIndex].Trim();
                account = account[(colonIndex + 1)..].Trim();
            }

            var title = issuer.Trim();
            if (title.Length == 0)
            {
                title = labelIssuer;
            }
            if (title.Length == 0)
            {
                title = account;
                account = null;
            }
            if (title.Length == 0)
            {
                return false;
            }
            if (account?.Length == 0)
            {
                account = null;
            }

            var secret = Base32Encoding.ToString(secretBase32).TrimEnd('=');

            otpauth = new OtpauthUri(title, secret, account, algorithm, digits);
            return true;
        }

        static class Fields
        {
            public const int Secret = 1;
            public const int Name = 2;
            public const int Issuer = 3;
            public const int Algorithm = 4;
            public const int Digits = 5;
            public const int Type = 6;
        }

        static class Types
        {
            public const int Unspecified = 0;
            public const int Hotp = 1;
            public const int Totp = 2;
        }

        static class Algorithms
        {
            public const int Unspecified = 0;
            public const int Sha1 = 1;
            public const int Sha256 = 2;
            public const int Sha512 = 3;
            public const int Md5 = 4;
        }

        static class Digits
        {
            public const int Unspecified = 0;
            public const int Six = 1;
            public const int Eight = 2;
        }
    }
}
