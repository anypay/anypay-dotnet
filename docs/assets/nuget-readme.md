# Anypayx: Anypay for .NET

The official C# client for the [Anypay](https://www.anypayx.com) API and its `com.anypayx` CloudEvents.

**Pre-release skeleton.** This version holds configuration and the CloudEvents type check only. The full client
(invoices, payment requests, accounts, webhooks, events) will be generated from
[anypay-spec](https://github.com/anypay/anypay-spec).

```csharp
using Anypay;

var client = new AnypayClient(accessToken: Environment.GetEnvironmentVariable("ANYPAY_ACCESS_TOKEN"));
AnypayEvents.IsEventType("com.anypayx.invoice.paid.v1"); // true
```

Source, docs and status: <https://github.com/anypay/anypay-dotnet>. MIT licensed.
