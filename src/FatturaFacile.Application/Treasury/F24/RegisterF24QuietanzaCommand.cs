// <copyright file="RegisterF24QuietanzaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Records the quietanza of an exported delegation and closes the ledger.</summary>
public sealed record RegisterF24QuietanzaCommand : ICommand<F24DelegationDto>, ITransactionalRequest
{
    /// <summary>Gets the delegation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the payment day.</summary>
    public Optional<DateOnly?> QuietanzaDate { get; init; }

    /// <summary>Gets the protocol of the quietanza.</summary>
    public Optional<string?> QuietanzaProtocol { get; init; }

    /// <summary>Gets the reference of the bank debit.</summary>
    public Optional<string?> QuietanzaBankReference { get; init; }

    /// <summary>Gets the receipt file.</summary>
    public TreasuryUpload? Receipt { get; init; }
}
