// <copyright file="MatchIntercompanyItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Matches an item by hand.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record MatchIntercompanyItemCommand(Guid Id) : IRequest<IntercompanyReconciliationItemDto>
{
    /// <summary>Gets the supplier document.</summary>
    public Guid? CounterpartDocumentId { get; init; }
}
