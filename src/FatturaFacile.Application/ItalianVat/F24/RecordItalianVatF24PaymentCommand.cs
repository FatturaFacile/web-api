// <copyright file="RecordItalianVatF24PaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Records a payment made with the F24.
/// </summary>
public sealed record RecordItalianVatF24PaymentCommand : ICommand<ItalianVatF24Dto>, ITransactionalRequest
{
    /// <summary>Gets the F24 payment.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the amount paid.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the payment date.</summary>
    public DateTime? PaidAt { get; init; }

    /// <summary>Gets the reference of the F24.</summary>
    public string? Reference { get; init; }
}
