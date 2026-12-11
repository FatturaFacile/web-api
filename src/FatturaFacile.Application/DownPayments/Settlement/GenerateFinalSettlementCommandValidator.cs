// <copyright file="GenerateFinalSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Validates <see cref="GenerateFinalSettlementCommand"/> (Laravel "FinalSettlementRequest").
/// </summary>
public sealed class GenerateFinalSettlementCommandValidator : AbstractValidator<GenerateFinalSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateFinalSettlementCommandValidator"/> class.
    /// </summary>
    public GenerateFinalSettlementCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "date", command.Date, Presence.Optional);
            _ = ContractRules.Filled(failures, "due_date", command.DueDate, Presence.Optional);
            ContractRules.OneOf(failures, "document_type", command.DocumentType, Presence.Optional, GenerateFinalSettlementCommand.DocumentTypes);
            ContractRules.Text(failures, "payment_method", command.PaymentMethod, Presence.Optional, 4);
            if (command.ImputeDepositIds.Value is { Count: > GenerateFinalSettlementCommand.MaxDeposits })
            {
                ContractRules.Add(failures, "impute_deposit_ids", $"The impute deposit ids field must not have more than {GenerateFinalSettlementCommand.MaxDeposits} items.");
            }

            if (command.ImputeDepositIds.Value is { } ids && ids.Any(id => !Guid.TryParseExact(id, "D", out _)))
            {
                ContractRules.Add(failures, "impute_deposit_ids.*", "The impute deposit ids.* field must be a valid UUID.");
            }
        });
    }
}
