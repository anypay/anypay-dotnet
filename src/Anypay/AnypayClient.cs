using System;

namespace Anypay
{
    /// <summary>Constants shared by every part of the Anypay SDK.</summary>
    public static class AnypaySdk
    {
        /// <summary>The SDK version; <c>0.0.0</c> until the first release.</summary>
        public const string Version = "0.0.0";

        /// <summary>The production API.</summary>
        public static readonly Uri DefaultBaseAddress = new Uri("https://api.anypayx.com/");
    }

    /// <summary>Settings for an <see cref="AnypayClient"/>. <see cref="ToString"/> is safe to log: the access token is redacted.</summary>
    public sealed class AnypayClientOptions
    {
        /// <summary>Where requests go.</summary>
        public Uri BaseAddress { get; set; } = AnypaySdk.DefaultBaseAddress;

        /// <summary>The merchant access token, if any.</summary>
        public string? AccessToken { get; set; }

        /// <summary>The <c>User-Agent</c> header sent with every request.</summary>
        public string UserAgent { get; set; } = "anypay-dotnet/" + AnypaySdk.Version;

        /// <inheritdoc />
        public override string ToString() =>
            $"AnypayClientOptions {{ BaseAddress = {BaseAddress}, AccessToken = {(AccessToken == null ? "null" : "<redacted>")}, UserAgent = {UserAgent} }}";
    }

    /// <summary>
    /// The Anypay API client. This is a placeholder: it holds configuration only. Operations (invoices, payment requests,
    /// accounts, webhooks, events) will be generated from anypay-spec.
    /// </summary>
    public sealed class AnypayClient
    {
        /// <summary>Creates a client with the given options.</summary>
        public AnypayClient(AnypayClientOptions options)
        {
            Options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>Creates a client for the production API with an optional access token.</summary>
        public AnypayClient(string? accessToken = null)
            : this(new AnypayClientOptions { AccessToken = accessToken })
        {
        }

        /// <summary>The client's settings.</summary>
        public AnypayClientOptions Options { get; }

        /// <inheritdoc />
        public override string ToString() => $"AnypayClient {{ {Options} }}";
    }
}
