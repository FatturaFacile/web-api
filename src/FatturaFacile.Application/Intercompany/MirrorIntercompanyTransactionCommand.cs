// <copyright file="MirrorIntercompanyTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Creates or retries the mirror of a transaction.
/// </summary>
/// <param name="Id">The transaction.</param>
public sealed record MirrorIntercompanyTransactionCommand(Guid Id) : IRequest<IntercompanyTransactionDto>
{
    /// <summary>Gets the mirror mode.</summary>
    public string? Mode { get; init; }

    /// <summary>Gets the version the change is based on.</summary>
    public int? ExpectedVersion { get; init; }
}
