using System.Text.RegularExpressions;

namespace Anypay
{
    /// <summary>Helpers for Anypay CloudEvents.</summary>
    public static class AnypayEvents
    {
        /// <summary>The prefix of every Anypay CloudEvents <c>type</c>.</summary>
        public const string TypePrefix = "com.anypayx.";

        // Same pattern as anypay-spec's event linter, with the com.anypayx namespace.
        private static readonly Regex TypePattern = new Regex(
            @"^com\.anypayx(\.[a-z][a-z0-9]*){2,}\.v[1-9][0-9]*\z",
            RegexOptions.CultureInvariant);

        /// <summary>
        /// Reports whether <paramref name="type"/> is a well-formed Anypay CloudEvents type,
        /// <c>com.anypayx.&lt;resource&gt;.&lt;action&gt;.v&lt;N&gt;</c>, for example <c>com.anypayx.invoice.paid.v1</c>.
        /// </summary>
        public static bool IsEventType(string? type) => type != null && TypePattern.IsMatch(type);
    }
}
