// <copyright file="ClmContractFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// The rules of the CLM contract forms (Laravel "DraftClmContractRequest" and "UpdateClmContractRequest"): required on
/// drafting, "sometimes" on a change.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public abstract class ClmContractFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ClmContractFields
{
    private const decimal MaxPercentage = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClmContractFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the form drafts a contract (otherwise it changes one).</param>
    protected ClmContractFieldsValidator(bool isCreate)
    {
        var needed = isCreate ? Presence.Required : Presence.RequiredWhenSent;
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, needed, ClmContractAgreement.TitleMaxLength);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, ClmContractAgreement.DescriptionMaxLength);
            ContractRules.OneOf(failures, "counterparty_type", command.CounterpartyType, needed, ClmCounterpartyTypes.All);
            ContractRules.Text(failures, "counterparty_name", command.CounterpartyName, Presence.Optional, ClmContractAgreement.TitleMaxLength);
            ContractRules.OneOf(failures, "category", command.Category, needed, ClmContractCategories.All);
            _ = ContractRules.Filled(failures, "effective_date", command.EffectiveDate, needed);
            ContractRules.OneOf(failures, "renewal_type", command.RenewalType, needed, ClmRenewalTypes.All);
            ClmValidation.Whole(failures, "renewal_term_months", command.RenewalTermMonths, Presence.Optional, min: 1, max: 600);
            ClmValidation.Whole(failures, "termination_notice_days", command.TerminationNoticeDays, needed, min: 0, max: 3650);
            ContractRules.Amount(failures, "total_contract_value", command.TotalContractValue, needed, min: 0m, max: null);
            ClmValidation.ExactLength(failures, "currency", command.Currency, needed, length: 3);
            ContractRules.OneOf(failures, "indexation_rule", command.IndexationRule, needed, ClmIndexationRules.All);
            Percentage(failures, command.IndexationPercentage);
            ContractRules.OneOf(failures, "governing_law", command.GoverningLaw, needed, ClmGoverningLaws.All);
            if (isCreate)
            {
                ClmValidation.NotBefore(failures, "initial_end_date", command.InitialEndDate.Value, command.EffectiveDate.Value, "effective_date");
            }
        });
    }

    /// <summary>Checks the clauses sent with a contract.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field the clauses are sent in.</param>
    /// <param name="clauses">The clauses.</param>
    /// <param name="codeRequired">Whether every clause needs a code.</param>
    protected static void CheckClauses(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<ClmClauseInput>?> clauses, bool codeRequired)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (clauses.Value is not { } list)
        {
            return;
        }

        for (var index = 0; index < list.Count; index++)
        {
            var key = field + "." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var clause = list[index];
            ContractRules.Text(failures, key + "clause_code", clause.ClauseCode, codeRequired ? Presence.Required : Presence.Optional, ClmClauseTemplate.CodeMaxLength);
            ContractRules.OneOf(failures, key + "category", clause.Category, Presence.Required, ClmClauseCategories.All);
            ContractRules.Text(failures, key + "title", clause.Title, Presence.Required, ClmClauseTemplate.TitleMaxLength);
            ContractRules.Text(failures, key + "body", clause.Body, Presence.Required, int.MaxValue);
        }
    }

    private static void Percentage(ICollection<ValidationFailure> failures, Optional<decimal?> value)
    {
        if (value.Value is { } percentage && (percentage < -MaxPercentage || percentage > MaxPercentage))
        {
            ContractRules.Add(failures, "indexation_percentage", "The indexation percentage field must be between -100 and 100.");
        }
    }
}
