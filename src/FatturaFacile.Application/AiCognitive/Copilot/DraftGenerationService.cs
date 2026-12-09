// <copyright file="DraftGenerationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Drafts multilingual customer e-mails, payment reminders and quote cover letters (Laravel "DraftGenerationService"). The user always
/// reviews the text: the service returns a subject and a body and sends nothing.
/// </summary>
/// <param name="gateway">The model gateway.</param>
public sealed class DraftGenerationService(IAiProviderGateway gateway)
{
    /// <summary>The kind of draft for a customer e-mail.</summary>
    public const string CustomerEmail = "customer_email";

    /// <summary>The kind of draft for a payment reminder.</summary>
    public const string PaymentReminder = "payment_reminder";

    /// <summary>The kind of draft for the cover letter of a quote.</summary>
    public const string QuoteCoverLetter = "quote_cover_letter";

    /// <summary>The most characters of the subject.</summary>
    public const int MaxSubject = 200;

    private const int MaxAnswerTokens = 700;

    private const double Temperature = 0.4;

    private static readonly IReadOnlyDictionary<string, string> LanguageNames = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["it-CH"] = "Swiss Italian",
        ["de-CH"] = "Swiss German (Hochdeutsch with Swiss spelling, no ß)",
        ["fr-CH"] = "Swiss French",
        ["en"] = "English",
        ["it-IT"] = "Italian (Italy)",
    };

    /// <summary>Gets the purposes a draft may have.</summary>
    public static IReadOnlyList<string> Purposes { get; } = [CustomerEmail, PaymentReminder, QuoteCoverLetter];

    /// <summary>Gets the languages a draft may be written in.</summary>
    public static IReadOnlyList<string> Locales { get; } = [.. LanguageNames.Keys];

    /// <summary>Drafts a text.</summary>
    /// <param name="userId">The user who asked.</param>
    /// <param name="purpose">The purpose, one of <see cref="Purposes"/>.</param>
    /// <param name="locale">The language, one of <see cref="Locales"/>.</param>
    /// <param name="facts">The facts the draft may use (names, amounts, dates, invoice numbers).</param>
    /// <param name="instructions">An extra instruction of the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subject and the body.</returns>
    /// <exception cref="BusinessRuleViolationException">The purpose or the language is unknown, or the model did not return a usable draft.</exception>
    public Task<DraftDto> DraftAsync(
        Guid? userId,
        string purpose,
        string locale,
        IReadOnlyDictionary<string, string?> facts,
        string? instructions,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(purpose);
        ArgumentNullException.ThrowIfNull(locale);
        ArgumentNullException.ThrowIfNull(facts);
        return DraftCoreAsync(userId, purpose, locale, facts, instructions, cancellationToken);
    }

    private static string Clean(string text) => PromptLibrary.Defuse(PromptSanitizer.Prompt(text));

    private async Task<DraftDto> DraftCoreAsync(
        Guid? userId,
        string purpose,
        string locale,
        IReadOnlyDictionary<string, string?> facts,
        string? instructions,
        CancellationToken cancellationToken)
    {
        if (!Purposes.Contains(purpose, StringComparer.Ordinal) || !LanguageNames.TryGetValue(locale, out var language))
        {
            throw AiCognitiveErrors.UnknownDraft();
        }

        var lines = facts
            .Where(f => !string.IsNullOrEmpty(f.Value))
            .Select(f => Clean(f.Key) + ": " + Clean(f.Value!));
        var extra = instructions is null ? string.Empty : "\nExtra instruction of the user: " + Clean(instructions);
        var request = new AiCompletionRequest(
            AiTaskTypes.Drafting,
            PromptLibrary.SystemPrompt("drafting.email") + $"\nPurpose: {purpose}. Write in {language}.",
            "<facts>\n" + string.Join('\n', lines) + "\n</facts>" + extra,
            DataClassifications.ConfidentialPii,
            userId,
            MaxTokens: MaxAnswerTokens,
            Temperature: Temperature,
            ExpectJson: true,
            Cacheable: false);
        var result = await gateway.CompleteAsync(request, cancellationToken).ConfigureAwait(false);
        var json = result.Json();
        var subject = AiNode.StringOnly(json?["subject"]);
        var body = AiNode.StringOnly(json?["body"]);
        return subject is null || body is null
            ? throw AiCognitiveErrors.UnusableDraft()
            : new DraftDto(AiText.Truncate(subject.Trim(), MaxSubject), body.Trim(), locale);
    }
}
