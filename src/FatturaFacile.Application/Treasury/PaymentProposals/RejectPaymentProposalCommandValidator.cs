// <copyright file="RejectPaymentProposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Validates <see cref="RejectPaymentProposalCommand"/> (the inline rule of the Laravel "PaymentProposalController::reject").
/// </summary>
public sealed class RejectPaymentProposalCommandValidator : AbstractValidator<RejectPaymentProposalCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPaymentProposalCommandValidator"/> class.
    /// </summary>
    public RejectPaymentProposalCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, PaymentProposal.ReasonMaxLength));
    }
}
