// <copyright file="DeleteIndustrialCostCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Deletes a center without children or results.</summary>
/// <param name="Id">The center.</param>
public sealed record DeleteIndustrialCostCenterCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
