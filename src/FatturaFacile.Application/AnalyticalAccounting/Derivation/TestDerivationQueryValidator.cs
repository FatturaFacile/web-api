// <copyright file="TestDerivationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>Validates <see cref="TestDerivationQuery"/> (Laravel "DerivationTestRequest").</summary>
public sealed class TestDerivationQueryValidator : AbstractValidator<TestDerivationQuery>
{
    private const int MaxJournalType = 40;
    private const int MaxCounterpartyType = 20;

    /// <summary>Initializes a new instance of the <see cref="TestDerivationQueryValidator"/> class.</summary>
    public TestDerivationQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.JournalType is { Length: > MaxJournalType })
            {
                ContractRules.Add(failures, "journal_type", "The journal type field must not be greater than 40 characters.");
            }

            if (query.CounterpartyType is { Length: > MaxCounterpartyType })
            {
                ContractRules.Add(failures, "counterparty_type", "The counterparty type field must not be greater than 20 characters.");
            }

            if (query.Chosen.CostElementType is { } element && !AnalyticalContract.CostElementTypes.Contains(element, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "explicit.cost_element_type", "The selected explicit.cost element type is invalid.");
            }
        });
    }
}
