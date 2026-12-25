// <copyright file="CancelIntercompanyTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Reverses both journal entries of an intercompany operation and voids its documents.</summary>
public sealed record CancelIntercompanyTransactionCommand : ICommand<IntercompanyTransactionDetailDto>, ITransactionalRequest
{
    /// <summary>Gets the operation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the reversal, today by default.</summary>
    public DateOnly? ReversalDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
