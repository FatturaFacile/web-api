// <copyright file="SyncIntercompanyPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Carries the payment of the source document of a transaction to its mirror.
/// </summary>
/// <param name="Id">The transaction.</param>
public sealed record SyncIntercompanyPaymentCommand(Guid Id) : IRequest<IntercompanyTransactionDto>
{
    /// <summary>Gets the version the change is based on.</summary>
    public int? ExpectedVersion { get; init; }
}
