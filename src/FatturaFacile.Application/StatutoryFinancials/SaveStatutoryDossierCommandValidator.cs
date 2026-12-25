// <copyright file="SaveStatutoryDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="SaveStatutoryDossierCommand"/>.</summary>
public sealed class SaveStatutoryDossierCommandValidator : AbstractValidator<SaveStatutoryDossierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveStatutoryDossierCommandValidator"/> class.</summary>
    public SaveStatutoryDossierCommandValidator()
    {
        _ = RuleFor(c => c.FiscalYearId)
            .Must((command, value) => command.Id is not null || value.Or(fallback: null) is not null)
            .OverridePropertyName("fiscal_year_id")
            .WithMessage("The fiscal year id field is required.");
        _ = RuleFor(c => c.AccountingStandard)
            .Must((command, value) => command.Id is not null || !string.IsNullOrEmpty(value.Or(fallback: null)))
            .OverridePropertyName("accounting_standard")
            .WithMessage("The accounting standard field is required.");
        OneOf(c => c.AccountingStandard, "accounting_standard", StatutoryVocabulary.Standards);
        OneOf(c => c.RoundingToUnitMode, "rounding_to_unit_mode", StatutoryVocabulary.RoundingModes);
        OneOf(c => c.IncomeStatementMethod, "income_statement_method", StatutoryVocabulary.IncomeStatementMethods);
        OneOf(c => c.CashFlowMethod, "cash_flow_method", StatutoryVocabulary.CashFlowMethods);
        OneOf(c => c.Locale, "locale", StatutoryVocabulary.Languages);
        _ = RuleFor(c => c.Title)
            .Must(v => v.Or(fallback: null) is not { Length: > 160 })
            .OverridePropertyName("title")
            .WithMessage("The title field must not be greater than 160 characters.");
        _ = RuleFor(c => c.Currency)
            .Must(v => !v.HasValue || v.Value is { Length: 3 })
            .OverridePropertyName("currency")
            .WithMessage("The currency field must be 3 characters.");
        NotNegative(c => c.ShareCapital, "share_capital");
        NotNegative(c => c.Dividends, "dividends");
        NotNegative(c => c.OtherReserves, "other_reserves");
        _ = RuleFor(c => c.Options)
            .Must(v => v.Or(fallback: null) is not { } options || ValidOptions(options))
            .OverridePropertyName("options")
            .WithMessage("The options field is invalid: the cost of goods shares are percentages between 0 and 100.");
        _ = RuleFor(c => c.HiddenReservesConfig)
            .Must(v => v.Or(fallback: null) is not { } config || ValidReserves(config))
            .OverridePropertyName("hidden_reserves_config")
            .WithMessage("The hidden reserves config field is invalid.");
    }

    private static bool ValidOptions(JsonElement options) =>
        options.ValueKind == JsonValueKind.Object
        && (!options.TryGetProperty("cogs_allocation", out var shares) || ValidShares(shares));

    private static bool ValidShares(JsonElement shares) =>
        shares.ValueKind == JsonValueKind.Null
        || (shares.ValueKind == JsonValueKind.Object && shares.Deserialize<Dictionary<string, JsonElement>>()!.Values.All(v => Within(v, 0m, 100m)));

    private static bool Within(JsonElement value, decimal min, decimal max) =>
        value.ValueKind == JsonValueKind.Null || (Number(value) is { } number && number >= min && number <= max);

    private static bool ValidReserves(JsonElement config)
    {
        if (config.ValueKind != JsonValueKind.Object
            || !config.TryGetProperty("enabled", out var enabled)
            || enabled.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            return false;
        }

        bool Optional(string name, decimal max) => !config.TryGetProperty(name, out var value) || Within(value, 0m, max);
        return Optional("tax_rate_percent", 100m)
            && Optional("reserves_created", decimal.MaxValue)
            && Optional("reserves_released", decimal.MaxValue)
            && ValidItems(config);
    }

    private static bool ValidItems(JsonElement config) =>
        !config.TryGetProperty("items", out var items)
        || items.ValueKind == JsonValueKind.Null
        || ValidItemList(items);

    private static bool ValidItemList(JsonElement items) =>
        items.ValueKind == JsonValueKind.Array && items.GetArrayLength() <= 50 && items.Deserialize<List<JsonElement>>()!.TrueForAll(ValidItem);

    private static bool ValidItem(JsonElement item) =>
        item.ValueKind == JsonValueKind.Object && HasLabel(item) && HasNumber(item, "book_value") && HasNumber(item, "fer_value");

    private static bool HasLabel(JsonElement item) =>
        item.TryGetProperty("label", out var label) && label.ValueKind == JsonValueKind.String && label.GetString()!.Length <= 160;

    private static bool HasNumber(JsonElement item, string name) => item.TryGetProperty(name, out var value) && Number(value) is not null;

    private static decimal? Number(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : null;

    private void OneOf(
        System.Linq.Expressions.Expression<Func<SaveStatutoryDossierCommand, Optional<string?>>> field,
        string name,
        IReadOnlyList<string> allowed) =>
        _ = RuleFor(field)
            .Must(v => v.Or(fallback: null) is not { } value || allowed.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName(name)
            .WithMessage($"The selected {name.Replace('_', ' ')} is invalid.");

    private void NotNegative(System.Linq.Expressions.Expression<Func<SaveStatutoryDossierCommand, Optional<decimal?>>> field, string name) =>
        _ = RuleFor(field)
            .Must(v => v.Or(fallback: null) is not < 0m)
            .OverridePropertyName(name)
            .WithMessage($"The {name.Replace('_', ' ')} field must be at least 0.");
}
