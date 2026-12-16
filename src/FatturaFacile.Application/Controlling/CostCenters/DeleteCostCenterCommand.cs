// <copyright file="DeleteCostCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Deletes a cost center that has no children.</summary>
/// <param name="Id">The cost center.</param>
public sealed record DeleteCostCenterCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
