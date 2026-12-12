// <copyright file="ListTreasuryMovementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Validates <see cref="ListTreasuryMovementsQuery"/> (the inline rules of the Laravel "TreasuryMovementController::index").
/// </summary>
public sealed class ListTreasuryMovementsQueryValidator : AbstractValidator<ListTreasuryMovementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListTreasuryMovementsQueryValidator"/> class.
    /// </summary>
    public ListTreasuryMovementsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.MovementType) && !TreasuryMovementTypes.All.Contains(query.MovementType, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "movement_type", "The selected movement type is invalid.");
            }

            if (!string.IsNullOrEmpty(query.BankAccountId) && !Guid.TryParse(query.BankAccountId, out _))
            {
                ContractRules.Add(failures, "bank_account_id", "The bank account id field must be a valid UUID.");
            }
        });
    }
}
