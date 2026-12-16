// <copyright file="CreateCostCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Creates a cost center.</summary>
public sealed record CreateCostCenterCommand : CostCenterFields, ICommand<CostCenterDto>, ITransactionalRequest;
