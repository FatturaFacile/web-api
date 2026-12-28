// <copyright file="CommunicationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Communication;

namespace FatturaFacile.Application.Communication;

/// <summary>The shapes of the values the communication endpoints accept.</summary>
public static partial class CommunicationRules
{
    /// <summary>The most variables a request can send.</summary>
    public const int MaxVariables = 50;

    private const int RegexTimeoutMilliseconds = 1000;

    private const int MaxEmailLength = 255;

    [GeneratedRegex(@"^[a-z][a-z0-9_.]{1,99}\z", RegexOptions.None, RegexTimeoutMilliseconds)]
    private static partial Regex Code { get; }

    [GeneratedRegex(@"^[a-z]{2}([_-][A-Z]{2})?\z", RegexOptions.ExplicitCapture, RegexTimeoutMilliseconds)]
    private static partial Regex Locale { get; }

    [GeneratedRegex(@"^[^@\s<>,;""]+@[^@\s<>,;""]+\z", RegexOptions.None, RegexTimeoutMilliseconds)]
    private static partial Regex Email { get; }

    [GeneratedRegex(@"^\+?[0-9][0-9 ()\-]{4,28}\z", RegexOptions.None, RegexTimeoutMilliseconds)]
    private static partial Regex Phone { get; }

    [GeneratedRegex(@"^(-?[0-9]{1,20}|@[A-Za-z0-9_]{5,32})\z", RegexOptions.ExplicitCapture, RegexTimeoutMilliseconds)]
    private static partial Regex Chat { get; }

    /// <summary>Tells whether a template code is well formed.</summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsCode(string? code) => code is not null && Code.IsMatch(code);

    /// <summary>Normalizes a language ("it", "it_CH" or "it-CH" become "it" or "it-CH").</summary>
    /// <param name="locale">The sent language.</param>
    /// <returns>The language, or null when it has no valid shape.</returns>
    public static string? NormalizeLocale(string? locale) =>
        locale is not null && Locale.IsMatch(locale) ? locale.Replace('_', '-') : null;

    /// <summary>Tells whether a recipient has the shape of the channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="recipient">The recipient.</param>
    /// <returns><see langword="true"/> when it has.</returns>
    public static bool IsRecipient(string? channel, string? recipient) => recipient is not null && channel switch
    {
        CommunicationChannelCodes.Email => recipient.Length <= MaxEmailLength && Email.IsMatch(recipient),
        CommunicationChannelCodes.Sms or CommunicationChannelCodes.WhatsApp => Phone.IsMatch(recipient),
        CommunicationChannelCodes.Telegram => Chat.IsMatch(recipient),
        _ => false,
    };

    /// <summary>Tells whether every variable is a text or a number of a bounded length.</summary>
    /// <param name="variables">The variables.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    public static bool AreVariables(IReadOnlyDictionary<string, JsonElement>? variables) =>
        variables is null
        || (variables.Count <= MaxVariables && variables.Values.All(v => IsScalar(v, CommunicationText.MaxValueLength)));

    /// <summary>Tells whether a value is missing, or a text or number of a bounded length.</summary>
    /// <param name="value">The value.</param>
    /// <param name="maxLength">The longest text.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsScalar(JsonElement value, int maxLength) =>
        value.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array) && value.ToString().Length <= maxLength;
}
