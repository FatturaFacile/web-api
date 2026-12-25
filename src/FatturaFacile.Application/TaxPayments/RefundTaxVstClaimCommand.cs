// <copyright file="RefundTaxVstClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Records the refund received from the ESTV.</summary>
public sealed record RefundTaxVstClaimCommand : ICommand<TaxVstRefundClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the record.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaidOn { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the reference.</summary>
    public string? PaymentReference { get; init; }
}
