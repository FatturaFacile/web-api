// <copyright file="GetSubcontractOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>One subcontract order.</summary>
public sealed record GetSubcontractOrderQuery : IQuery<SubcontractOrderDto>
{
    /// <summary>Gets the subcontract order.</summary>
    public Guid Id { get; init; }
}
