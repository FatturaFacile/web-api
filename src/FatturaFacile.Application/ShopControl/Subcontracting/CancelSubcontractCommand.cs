// <copyright file="CancelSubcontractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Cancels a subcontract order with nothing received.</summary>
public sealed record CancelSubcontractCommand : ICommand<SubcontractOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the subcontract order.</summary>
    public Guid Id { get; init; }
}
