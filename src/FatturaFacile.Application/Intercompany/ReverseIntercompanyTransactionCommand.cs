// <copyright file="ReverseIntercompanyTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reverses the mirror of a transaction.
/// </summary>
/// <param name="Id">The transaction.</param>
public sealed record ReverseIntercompanyTransactionCommand(Guid Id) : IRequest<IntercompanyTransactionDto>
{
    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the version the change is based on.</summary>
    public int? ExpectedVersion { get; init; }
}
