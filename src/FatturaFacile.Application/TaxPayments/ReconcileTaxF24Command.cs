// <copyright file="ReconcileTaxF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Registers the quietanza of an exported delegation (Laravel "ReconcileF24QuietanzaCommand").</summary>
public sealed record ReconcileTaxF24Command : ICommand<TaxF24Dto>, ITransactionalRequest
{
    /// <summary>Gets the delegation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the protocol number; read from the receipt when absent.</summary>
    public string? ProtocolNumber { get; init; }

    /// <summary>Gets the payment date; read from the receipt when absent.</summary>
    public DateOnly? PaidOn { get; init; }

    /// <summary>Gets the receipt.</summary>
    public TreasuryUpload? Receipt { get; init; }
}
