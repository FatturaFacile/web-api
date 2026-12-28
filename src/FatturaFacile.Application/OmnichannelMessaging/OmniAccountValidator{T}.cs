// <copyright file="OmniAccountValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The member rules shared by the account validators.</summary>
/// <typeparam name="T">The command.</typeparam>
public abstract partial class OmniAccountValidator<T> : AbstractValidator<T>
{
    private const int MaxKeywords = 20;
    private const int MinDelayMinutes = 1;
    private const int MaxDelayMinutes = 1440;
    private const int MaxCredentialLength = 1000;

    /// <summary>Initializes a new instance of the <see cref="OmniAccountValidator{T}"/> class.</summary>
    /// <param name="input">Reads the members.</param>
    protected OmniAccountValidator(Func<T, OmniAccountInput> input)
    {
        _ = RuleFor(c => input(c).WabaPhoneNumberId).MaximumLength(60).Matches(Digits).OverridePropertyName("waba_phone_number_id");
        _ = RuleFor(c => input(c).WabaBusinessAccountId).MaximumLength(60).Matches(Digits).OverridePropertyName("waba_business_account_id");
        _ = RuleFor(c => input(c).TelegramBotUsername).Matches(BotName).OverridePropertyName("telegram_bot_username");
        _ = RuleFor(c => input(c).AlphanumericSenderId).Matches(Sender).OverridePropertyName("alphanumeric_sender_id");
        _ = RuleFor(c => input(c).AgcomAliasRegistrationCode).MaximumLength(60).OverridePropertyName("agcom_alias_registration_code");
        _ = RuleFor(c => input(c).Credentials).Must(AreSafe).OverridePropertyName("credentials")
            .WithMessage("A credential is too long or contains characters that are not allowed.");
        _ = RuleFor(c => input(c).WebhookSecret).Length(8, 200).When(c => !string.IsNullOrEmpty(input(c).WebhookSecret)).OverridePropertyName("webhook_secret");
        _ = RuleFor(c => input(c).VerifyToken).Length(8, 200).When(c => !string.IsNullOrEmpty(input(c).VerifyToken)).OverridePropertyName("verify_token");
        _ = RuleFor(c => input(c).OptOutKeywords)
            .Must(k => k is null || (k.Count <= MaxKeywords && k.All(w => w is { Length: <= 30 })))
            .OverridePropertyName("opt_out_keywords")
            .WithMessage("At most 20 keywords of 30 characters.");
        _ = RuleFor(c => input(c).FallbackDelayMinutes).InclusiveBetween(MinDelayMinutes, MaxDelayMinutes).OverridePropertyName("fallback_delay_minutes");
    }

    [GeneratedRegex("^[0-9]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Digits { get; }

    [GeneratedRegex("^@?[A-Za-z0-9_]{3,64}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BotName { get; }

    [GeneratedRegex("^[A-Za-z0-9 ]{1,11}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Sender { get; }

    [GeneratedRegex("^[A-Za-z0-9:_-]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Token { get; }

    private static bool AreSafe(IReadOnlyDictionary<string, string?>? credentials) =>
        credentials?.All(p => p.Value is null || (p.Value.Length <= MaxCredentialLength && !p.Value.Trim().Any(char.IsControl) && IsPathSafe(p.Key, p.Value.Trim()))) != false;

    private static bool IsPathSafe(string key, string value) => key switch
    {
        OmniCredentialKeys.BotToken or OmniCredentialKeys.AccountSid => value.Length == 0 || Token.IsMatch(value),
        _ => true,
    };
}
