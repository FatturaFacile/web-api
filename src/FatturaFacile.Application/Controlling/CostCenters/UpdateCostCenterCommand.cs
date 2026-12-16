// <copyright file="UpdateCostCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Changes a cost center: the code, the name and the type are always sent, the other fields only when they change.</summary>
public sealed record UpdateCostCenterCommand : CostCenterFields, ICommand<CostCenterDto>, ITransactionalRequest
{
    /// <summary>Gets the cost center.</summary>
    public Guid Id { get; init; }
}
