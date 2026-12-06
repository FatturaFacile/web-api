// <copyright file="CancelLandedCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Cancels a draft landed cost.
/// </summary>
/// <param name="Id">The landed cost.</param>
public sealed record CancelLandedCostCommand(Guid Id) : ICommand<LandedCostDto>, ITransactionalRequest;
