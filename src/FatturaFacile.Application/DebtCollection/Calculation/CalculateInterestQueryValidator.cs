// <copyright file="CalculateInterestQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Calculation;

/// <summary>Validates <see cref="CalculateInterestQuery"/> (Laravel "CalculateInterestRequest").</summary>
public sealed class CalculateInterestQueryValidator : AbstractValidator<CalculateInterestQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateInterestQueryValidator"/> class.</summary>
    public CalculateInterestQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var hasItem = query.ReceivableItemId.Value is not null;
            var hasAmount = query.Amount.Value is not null;
            if (!hasItem && !hasAmount)
            {
                ContractRules.Add(failures, "receivable_item_id", "The receivable item id field is required when amount is not present.");
            }

            if (!hasItem && !hasAmount)
            {
                ContractRules.Add(failures, "amount", "The amount field is required when receivable item id is not present.");
            }

            if (!hasItem && query.DueDate.Value is null)
            {
                ContractRules.Add(failures, "due_date", "The due date field is required when receivable item id is not present.");
            }

            ContractRules.Amount(failures, "amount", query.Amount, Presence.Optional, min: 0m, max: null, minExclusive: true);
            ClmValidation.ExactLength(failures, "currency", query.Currency, Presence.Optional, 3);
            ContractRules.OneOf(failures, "jurisdiction", query.Jurisdiction, Presence.Optional, DebtJurisdictions.All);
            ClmValidation.Whole(failures, "level", query.Level, Presence.Optional, 0, 3);
        });
    }
}
