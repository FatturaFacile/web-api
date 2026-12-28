// <copyright file="TelemetryRedactor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Siem;

/// <summary>Removes credentials and personal identifiers from technical texts before they are stored.</summary>
public static partial class TelemetryRedactor
{
    /// <summary>The replacement of a secret.</summary>
    public const string Mask = "[REDACTED]";

    private static readonly HashSet<string> SensitiveKeys =
    [
        with(StringComparer.OrdinalIgnoreCase),
        "password", "password_confirmation", "current_password", "new_password", "passwd", "pwd", "secret", "client_secret", "token",
        "access_token", "refresh_token", "id_token", "api_key", "apikey", "x-api-key", "authorization", "cookie", "set-cookie", "otp",
        "pin", "cvv", "cvc", "card_number", "iban", "private_key", "recovery_code", "two_factor_code",
    ];

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9._~+/=-]{8,}", RegexOptions.IgnoreCase, 2000)]
    private static partial Regex BearerPattern { get; }

    [GeneratedRegex(@"\beyJ[A-Za-z0-9_-]{5,}\.[A-Za-z0-9_-]{5,}\.[A-Za-z0-9_-]*", RegexOptions.None, 2000)]
    private static partial Regex JwtPattern { get; }

    [GeneratedRegex(@"(?<key>[""']?(?:password|passwd|pwd|secret|client_secret|access_token|refresh_token|id_token|token|api[_-]?key|authorization|otp|cvv|cvc)[""']?\s*[:=]\s*)(?:""[^""]*""|'[^']*'|[^\s,&;}\]]+)", RegexOptions.IgnoreCase, 2000)]
    private static partial Regex AssignmentPattern { get; }

    [GeneratedRegex(@"\b756[.\s]?\d{4}[.\s]?\d{4}[.\s]?\d{2}\b", RegexOptions.None, 2000)]
    private static partial Regex AvsPattern { get; }

    [GeneratedRegex(@"\b[A-Z]{6}\d{2}[A-EHLMPR-T]\d{2}[A-Z]\d{3}[A-Z]\b", RegexOptions.IgnoreCase, 2000)]
    private static partial Regex TaxCodePattern { get; }

    [GeneratedRegex(@"\b[A-Z]{2}\d{2}(?: ?[A-Z0-9]{4}){2,7}(?: ?[A-Z0-9]{1,3})?\b", RegexOptions.None, 2000)]
    private static partial Regex IbanPattern { get; }

    [GeneratedRegex(@"\b\d(?:[ -]?\d){12,18}\b", RegexOptions.None, 2000)]
    private static partial Regex CardPattern { get; }

    /// <summary>Tells whether the value of a key is always a secret.</summary>
    /// <param name="key">The key.</param>
    /// <returns><see langword="true"/> for a sensitive key.</returns>
    public static bool IsSensitiveKey(string key) => SensitiveKeys.Contains(key);

    /// <summary>Redacts a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text without bearer tokens, JWTs, secret assignments, AVS numbers, tax codes, IBANs and card numbers.</returns>
    public static string Redact(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var result = BearerPattern.Replace(text, "Bearer " + Mask);
        result = JwtPattern.Replace(result, Mask);
        result = AssignmentPattern.Replace(result, "${key}" + Mask);
        result = AvsPattern.Replace(result, "[REDACTED:AVS]");
        result = TaxCodePattern.Replace(result, "[REDACTED:CF]");
        result = IbanPattern.Replace(result, "[REDACTED:IBAN]");
        return CardPattern.Replace(result, "[REDACTED:PAN]");
    }
}
