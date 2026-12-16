// <copyright file="CreateIndustrialCostCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Creates a cost center.</summary>
public sealed record CreateIndustrialCostCenterCommand : CostCenterFields, ICommand<IndustrialCostCenterDto>, ITransactionalRequest;
