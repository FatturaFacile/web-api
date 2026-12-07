// <copyright file="SaveConsolidationGroupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="SaveConsolidationGroupCommand"/> with the rules of Laravel "StoreConsolidationGroupRequest" (a creation: required
/// name and currency, the other fields nullable) and "UpdateConsolidationGroupRequest" (a change: every field "sometimes", so a field that
/// is sent is checked and cannot be null, except the goodwill years, the tax rate and the notes).
/// </summary>
public sealed class SaveConsolidationGroupCommandValidator : AbstractValidator<SaveConsolidationGroupCommand>
{
    private readonly IRepository<ConsolidationGroup> _groups;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveConsolidationGroupCommandValidator"/> class.
    /// </summary>
    /// <param name="groups">The group repository.</param>
    public SaveConsolidationGroupCommandValidator(IRepository<ConsolidationGroup> groups)
    {
        _groups = groups;
        _ = RuleFor(c => c).CustomAsync(ValidateAsync);
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static bool HasAtMostFourDecimals(decimal value) => decimal.Round(value, ConsolidationGroup.RateDecimals, MidpointRounding.AwayFromZero) == value;

    private static void CheckText(ValidationContext<SaveConsolidationGroupCommand> context, Optional<string?> sent, bool creating, string field, int max)
    {
        if (!sent.HasValue)
        {
            return;
        }

        if (sent.Value is null)
        {
            if (!creating)
            {
                context.AddFailure(field, $"The {Label(field)} field must be a string.");
            }
        }
        else if (sent.Value.Length > max)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckChoice(ValidationContext<SaveConsolidationGroupCommand> context, Optional<string?> sent, bool creating, string field, IReadOnlyList<string> vocabulary)
    {
        if (sent.HasValue && (sent.Value is null ? !creating : !ConsolidationVocabulary.Has(vocabulary, sent.Value)))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    private static void CheckFlag(ValidationContext<SaveConsolidationGroupCommand> context, Optional<bool?> sent, bool creating, string field)
    {
        if (sent.HasValue && sent.Value is null && !creating)
        {
            context.AddFailure(field, $"The {Label(field)} field must be true or false.");
        }
    }

    private static void CheckCurrency(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command, bool creating)
    {
        if (!creating && !command.GroupCurrency.HasValue)
        {
            return;
        }

        var currency = command.GroupCurrency.Value;
        if (string.IsNullOrEmpty(currency))
        {
            context.AddFailure("group_currency", "The group currency field is required.");
        }
        else if (currency.Length != ConsolidationGroup.CurrencyLength)
        {
            context.AddFailure("group_currency", "The group currency field must be 3 characters.");
        }
        else if (!currency.All(char.IsAsciiLetter))
        {
            context.AddFailure("group_currency", "The group currency field must only contain letters.");
        }
    }

    private static void CheckYears(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command)
    {
        if (command.GoodwillAmortisationYears.Value is { } years && years is < 1 or > ConsolidationGroup.MaxAmortisationYears)
        {
            context.AddFailure("goodwill_amortisation_years", "The goodwill amortisation years field must be between 1 and 100.");
        }
    }

    private static void CheckRate(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command)
    {
        if (command.UnrealisedProfitTaxRate.Value is not { } rate)
        {
            return;
        }

        if (rate is < 0 or > 100)
        {
            context.AddFailure("unrealised_profit_tax_rate", "The unrealised profit tax rate field must be between 0 and 100.");
        }
        else if (!HasAtMostFourDecimals(rate))
        {
            context.AddFailure("unrealised_profit_tax_rate", "The unrealised profit tax rate field must have 0-4 decimal places.");
        }
    }

    private static void CheckSyntheticAccounts(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command, bool creating)
    {
        if (!command.SyntheticAccounts.HasValue)
        {
            return;
        }

        if (command.SyntheticAccounts.Value is not { } codes)
        {
            if (!creating)
            {
                context.AddFailure("synthetic_accounts", "The synthetic accounts field must be an array.");
            }

            return;
        }

        foreach (var (role, code) in codes)
        {
            var key = "synthetic_accounts." + role;
            if (code is null)
            {
                context.AddFailure(key, $"The synthetic_accounts.{role} field must be a string.");
            }
            else if (code.Length > ConsolidationGroup.CodeMaxLength)
            {
                context.AddFailure(key, $"The synthetic_accounts.{role} field must not be greater than 40 characters.");
            }
        }
    }

    private static void CheckPolicies(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command, bool creating)
    {
        CheckChoice(context, command.EliminationDifferencePolicy, creating, "elimination_difference_policy", ConsolidationVocabulary.EliminationDifferencePolicies);
        CheckChoice(context, command.GoodwillMethod, creating, "goodwill_method", ConsolidationVocabulary.GoodwillMethods);
        CheckChoice(context, command.FairValueFirstYearRule, creating, "fair_value_first_year_rule", ConsolidationVocabulary.FairValueFirstYearRules);
        CheckChoice(context, command.NegativeGoodwillTreatment, creating, "negative_goodwill_treatment", ConsolidationVocabulary.NegativeGoodwillTreatments);
        CheckChoice(context, command.GoodwillTranslation, creating, "goodwill_translation", ConsolidationVocabulary.GoodwillTranslations);
    }

    private static void CheckCodes(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command, bool creating)
    {
        CheckText(context, command.TranslationReserveCode, creating, "translation_reserve_code", ConsolidationGroup.CodeMaxLength);
        CheckText(context, command.ConsolidationDifferenceCode, creating, "consolidation_difference_code", ConsolidationGroup.CodeMaxLength);
        CheckText(context, command.EquityMethodResultCode, creating, "equity_method_result_code", ConsolidationGroup.CodeMaxLength);
        CheckText(context, command.EquityMethodReserveCode, creating, "equity_method_reserve_code", ConsolidationGroup.CodeMaxLength);
    }

    private static void CheckFlags(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command, bool creating)
    {
        CheckFlag(context, command.RequireAccountMapping, creating, "require_account_mapping");
        CheckFlag(context, command.DeferredTaxOnUnrealisedProfit, creating, "deferred_tax_on_unrealised_profit");
        CheckFlag(context, command.IsActive, creating, "is_active");
    }

    private async Task CheckNameAsync(ValidationContext<SaveConsolidationGroupCommand> context, SaveConsolidationGroupCommand command, bool creating, CancellationToken cancellationToken)
    {
        if (!creating && !command.Name.HasValue)
        {
            return;
        }

        var name = command.Name.Value;
        if (string.IsNullOrWhiteSpace(name))
        {
            context.AddFailure("name", "The name field is required.");
        }
        else if (name.Length > ConsolidationGroup.NameMaxLength)
        {
            context.AddFailure("name", "The name field must not be greater than 190 characters.");
        }
        else if (await _groups.AnyAsync(g => g.Name == name && g.Id != command.Id, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure("name", ConsolidationErrors.NameTakenMessage);
        }
    }

    private async Task ValidateAsync(SaveConsolidationGroupCommand command, ValidationContext<SaveConsolidationGroupCommand> context, CancellationToken cancellationToken)
    {
        var creating = command.Id is null;
        await CheckNameAsync(context, command, creating, cancellationToken).ConfigureAwait(false);
        CheckCurrency(context, command, creating);
        CheckCodes(context, command, creating);
        CheckPolicies(context, command, creating);
        CheckFlags(context, command, creating);
        CheckYears(context, command);
        CheckRate(context, command);
        CheckSyntheticAccounts(context, command, creating);
        CheckText(context, command.Notes, creating: true, "notes", ConsolidationGroup.NotesMaxLength);
    }
}
