// <copyright file="UpdateIndustrialCostCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Changes a cost center.</summary>
public sealed record UpdateIndustrialCostCenterCommand : CostCenterFields, ICommand<IndustrialCostCenterDto>, ITransactionalRequest
{
    /// <summary>Gets the center.</summary>
    public Guid Id { get; init; }
}
