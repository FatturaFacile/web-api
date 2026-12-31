// <copyright file="ConfirmIntercompanyTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Posts a draft mirror.
/// </summary>
/// <param name="Id">The transaction.</param>
public sealed record ConfirmIntercompanyTransactionCommand(Guid Id) : IRequest<IntercompanyTransactionDto>
{
    /// <summary>Gets the version the change is based on.</summary>
    public int? ExpectedVersion { get; init; }
}
