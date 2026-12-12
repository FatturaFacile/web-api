// <copyright file="PostBankChargeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Validates <see cref="PostBankChargeCommand"/>, worded like the Laravel "StoreBankChargeRequest".
/// </summary>
public sealed class PostBankChargeCommandValidator : AbstractValidator<PostBankChargeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PostBankChargeCommandValidator"/> class.
    /// </summary>
    public PostBankChargeCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "movement_type", command.MovementType, Presence.Required, TreasuryMovementTypes.Charges);
            TreasuryRules.MovementAmount(failures, "amount", command.Amount);
            _ = ContractRules.Filled(failures, "movement_date", command.MovementDate, Presence.Required);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, TreasuryBankMovement.DescriptionMaxLength);
            ContractRules.Text(failures, "idempotency_key", command.IdempotencyKey, Presence.Required, TreasuryBankMovement.IdempotencyKeyMaxLength);
        });
    }
}
