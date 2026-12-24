// <copyright file="PayTaxSwissInstallmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Records a payment of an installment.</summary>
public sealed record PayTaxSwissInstallmentCommand : ICommand<TaxSwissScheduleDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the installment.</summary>
    public Guid? InstallmentId { get; init; }

    /// <summary>Gets the amount paid.</summary>
    public decimal? PaidAmount { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateOnly? PaymentDate { get; init; }

    /// <summary>Gets the QR-bill to link.</summary>
    public string? QrPayload { get; init; }
}
