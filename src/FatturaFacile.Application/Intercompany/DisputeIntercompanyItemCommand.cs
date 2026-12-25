// <copyright file="DisputeIntercompanyItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Disputes an item.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record DisputeIntercompanyItemCommand(Guid Id) : IRequest<IntercompanyReconciliationItemDto>
{
    /// <summary>Gets why.</summary>
    public string? Reason { get; init; }
}
