// <copyright file="ResolveRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="ResolveRmaCommand"/> (Laravel "RmaResolveRequest").
/// </summary>
public sealed class ResolveRmaCommandValidator : AbstractValidator<ResolveRmaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResolveRmaCommandValidator"/> class.
    /// </summary>
    public ResolveRmaCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, ResolveRmaCommand command)
    {
        ContractRules.OneOf(failures, "resolution_type", command.ResolutionType, Presence.Required, RmaResolutionTypes.All);
        ContractRules.Amount(failures, "refund_amount", command.RefundAmount, Presence.Optional, 0m, ResolveRmaCommand.MaxRefund);
        ContractRules.Text(failures, "credit_note_reference", command.CreditNoteReference, Presence.Optional, Rma.ReferenceMaxLength);
        _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, Rma.NotesMaxLength);
    }
}
