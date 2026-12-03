using System;
using Xunit;

namespace Anypay.Tests
{
    public class AnypayClientTests
    {
        [Fact]
        public void DefaultsPointAtProduction()
        {
            var client = new AnypayClient();
            Assert.Equal(new Uri("https://api.anypayx.com/"), client.Options.BaseAddress);
            Assert.Null(client.Options.AccessToken);
            Assert.Equal("anypay-dotnet/" + AnypaySdk.Version, client.Options.UserAgent);
        }

        [Fact]
        public void AcceptsTokenAndOptions()
        {
            var client = new AnypayClient(new AnypayClientOptions
            {
                AccessToken = "test-token",
                BaseAddress = new Uri("http://localhost:8000/"),
            });
            Assert.Equal("test-token", client.Options.AccessToken);
            Assert.Equal(new Uri("http://localhost:8000/"), client.Options.BaseAddress);
        }

        [Fact]
        public void RejectsNullOptions()
        {
            Assert.Throws<ArgumentNullException>(() => new AnypayClient((AnypayClientOptions)null!));
        }

        [Fact]
        public void ToStringRedactsTheToken()
        {
            var client = new AnypayClient("super-secret-token");
            foreach (var text in new[] { client.ToString(), client.Options.ToString(), $"{client.Options}" })
            {
                Assert.DoesNotContain("super-secret-token", text, StringComparison.Ordinal);
                Assert.Contains("<redacted>", text, StringComparison.Ordinal);
            }
        }
    }

    public class AnypayEventsTests
    {
        [Theory]
        [InlineData("com.anypayx.invoice.paid.v1")]
        [InlineData("com.anypayx.invoice.created.v1")]
        [InlineData("com.anypayx.payment.confirmed.v12")]
        [InlineData("com.anypayx.invoice.payment2.received.v1")]
        public void AcceptsWellFormedTypes(string type) => Assert.True(AnypayEvents.IsEventType(type));

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("com.anypay.invoice.paid.v1")]
        [InlineData("anypay.invoice.paid.v1")]
        [InlineData("com.anypayx.invoice.v1")]
        [InlineData("com.anypayx.invoice.paid")]
        [InlineData("com.anypayx.invoice.paid.v0")]
        [InlineData("com.anypayx.invoice.paid.v01")]
        [InlineData("com.anypayx.Invoice.paid.v1")]
        [InlineData("com.anypayx.invoice_x.paid.v1")]
        [InlineData("com.anypayx.invoice..paid.v1")]
        [InlineData("com.anypayx.1invoice.paid.v1")]
        [InlineData("com.anypayx.invoice.paid.v1.")]
        [InlineData("com.anypayx.invoice.paid.vx")]
        [InlineData("com.anypayx.invoice.paid.v1\n")]
        public void RejectsMalformedTypes(string? type) => Assert.False(AnypayEvents.IsEventType(type));
    }
}
