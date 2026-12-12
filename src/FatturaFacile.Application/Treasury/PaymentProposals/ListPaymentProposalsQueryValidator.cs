// <copyright file="ListPaymentProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Validates <see cref="ListPaymentProposalsQuery"/> (the inline rule of the Laravel "PaymentProposalController::index").
/// </summary>
public sealed class ListPaymentProposalsQueryValidator : AbstractValidator<ListPaymentProposalsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListPaymentProposalsQueryValidator"/> class.
    /// </summary>
    public ListPaymentProposalsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Status) && !PaymentProposalStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }
        });
    }
}
