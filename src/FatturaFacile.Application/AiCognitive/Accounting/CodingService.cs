// <copyright file="CodingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Proposes the expense account, the VAT code and the cost center of a bank transaction or an expense receipt (Laravel
/// "AccountingCopilotService::suggestCoding"). The model may only pick from the lists of the company, so it can never invent a code: a
/// code that is not in a list counts as no answer and zeroes the confidence of its field.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="catalogue">The lists of the company the model may pick from.</param>
/// <param name="policy">The automation policy.</param>
/// <param name="gateway">The model gateway.</param>
/// <param name="suggestions">The review queue.</param>
public sealed class CodingService(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    CodingCatalogue catalogue,
    AutomationPolicy policy,
    IAiProviderGateway gateway,
    SuggestionService suggestions)
{
    private const int MaxAnswerTokens = 500;

    private const int MaxDescription = 300;

    private const int MaxReasoning = 1000;

    private const string DefaultCountry = "CH";

    /// <summary>Proposes the coding of a transaction.</summary>
    /// <param name="userId">The user who asked.</param>
    /// <param name="request">The transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestion; the open one when the same source was already analysed.</returns>
    /// <exception cref="BusinessRuleViolationException">The lists of the company are empty or the answer is unreadable.</exception>
    public Task<CognitiveSuggestion> SuggestAsync(Guid? userId, CodingRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SuggestCoreAsync(userId, request, cancellationToken);
    }

    private static string Lists(string country, IReadOnlyList<LedgerAccount> chart, IReadOnlyList<LedgerVatCode> codes, IReadOnlyList<CostCenter> centers)
    {
        var rates = string.Join(", ", StatutoryVatRates.For(country).Select(rate => rate.ToString("0.0", CultureInfo.InvariantCulture)));
        var accountLines = string.Join('\n', chart.Select(a => $"{a.AccountCode} {a.Name}"));
        var codeLines = string.Join('\n', codes.Select(c => $"{c.Code} {c.Rate.ToString("G29", CultureInfo.InvariantCulture)}%"));
        var centerLines = string.Join('\n', centers.Select(c => $"{c.Code} {c.Name}"));
        return $"ACCOUNTS:\n{accountLines}\nVAT CODES (country {country}, statutory rates: {rates}):\n{codeLines}\nCOST CENTERS:\n{centerLines}";
    }

    private static string Prompt(string lists, CodingRequest request, string text) =>
        $"{lists}\n<source_text>\nCounterparty: {PromptLibrary.Defuse(PromptSanitizer.Prompt(request.Counterparty ?? "unknown"))}; amount: "
        + (request.Amount is { } amount ? amount.ToString("0.00", CultureInfo.InvariantCulture) : "unknown")
        + $"; text: {text}\n</source_text>";

    private static decimal FieldScore(JsonObject? scores, string field, JsonObject raw, bool found) =>
        found ? AiNode.Score(scores?[field] ?? raw["overall_confidence"]) : 0m;

    private static JsonObject Payload(string text, LedgerAccount? account, LedgerVatCode? vat, CostCenter? center) =>
#pragma warning disable IDE0028 // JsonObject is not a collection expression target.
        new()
        {
            ["description"] = AiText.Truncate(text, MaxDescription),
            ["gl_account_id"] = account?.Id.ToString("D"),
            ["account_code"] = account?.AccountCode,
            ["vat_code_id"] = vat?.Id.ToString("D"),
            ["vat_code"] = vat?.Code,
            ["vat_rate"] = vat?.Rate,
            ["cost_center_id"] = center?.Id.ToString("D"),
        };
#pragma warning restore IDE0028

    private async Task<CognitiveSuggestion> SuggestCoreAsync(Guid? userId, CodingRequest request, CancellationToken cancellationToken)
    {
        var country = await CountryAsync(cancellationToken).ConfigureAwait(false);
        var (chart, codes, centers) = await catalogue.LoadAsync(country, cancellationToken).ConfigureAwait(false);
        if (chart.Count == 0 || codes.Count == 0)
        {
            throw AiCognitiveErrors.EmptyCodingLists();
        }

        var rule = await policy.RuleAsync(SuggestionKinds.WorkflowOf(SuggestionKinds.AccountingCoding), cancellationToken).ConfigureAwait(false);
        var text = PromptLibrary.Defuse(PromptSanitizer.Prompt(request.Description));
        var completion = new AiCompletionRequest(
            AiTaskTypes.AccountingCoding,
            PromptLibrary.SystemPrompt("accounting.coding"),
            Prompt(Lists(country, chart, codes, centers), request, text),
            rule.Classification,
            userId,
            MaxTokens: MaxAnswerTokens,
            ExpectJson: true,
            PreferredProvider: rule.PreferredProvider);
        var result = await gateway.CompleteAsync(completion, cancellationToken).ConfigureAwait(false);
        var raw = result.Json() ?? throw AiCognitiveErrors.UnreadableCodingAnswer();

        // The model may only pick from the lists: an unknown code is no answer.
        var account = chart.FirstOrDefault(a => string.Equals(a.AccountCode, AiNode.Text(raw["account_code"]) ?? string.Empty, StringComparison.Ordinal));
        var vat = codes.FirstOrDefault(c => string.Equals(c.Code, AiNode.Text(raw["vat_code"]) ?? string.Empty, StringComparison.Ordinal));
        var center = centers.FirstOrDefault(c => string.Equals(c.Code, AiNode.Text(raw["cost_center_code"]) ?? string.Empty, StringComparison.Ordinal));
        var scores = raw["field_confidences"] as JsonObject;
#pragma warning disable IDE0028 // JsonObject is not a collection expression target.
        var confidences = new JsonObject
        {
            ["account"] = FieldScore(scores, "account", raw, account is not null),
            ["vat"] = FieldScore(scores, "vat", raw, vat is not null),
        };
#pragma warning restore IDE0028
        if (center is not null)
        {
            confidences["cost_center"] = FieldScore(scores, "cost_center", raw, found: true);
        }

        var overall = new[] { AiNode.Score(raw["overall_confidence"]), (decimal)confidences["account"]!, (decimal)confidences["vat"]!, center is null ? 1m : (decimal)confidences["cost_center"]! }.Min();
        var proposal = new SuggestionProposal(
            SuggestionKinds.AccountingCoding,
            request.SourceType,
            Payload(text, account, vat, center),
            Math.Round(overall, 2, MidpointRounding.AwayFromZero),
            request.SourceReference,
            text,
            confidences,
            request.Amount,
            AiNode.Text(raw["reasoning"]) is { } reasoning ? AiText.Truncate(reasoning, MaxReasoning) : null,
#pragma warning disable IDE0028 // JsonArray is not a collection expression target.
            new JsonArray(new JsonObject { ["type"] = request.SourceType, ["reference"] = request.SourceReference }),
#pragma warning restore IDE0028
            SuggestionPriorities.Normal,
            result.Provider,
            result.Model,
            userId);
        return await suggestions.ProposeAsync(proposal, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> CountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.IsNullOrWhiteSpace(tenant?.Country) ? DefaultCountry : tenant.Country.Trim().ToUpperInvariant();
    }
}
