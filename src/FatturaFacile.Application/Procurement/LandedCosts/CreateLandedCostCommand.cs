// <copyright file="CreateLandedCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Creates a draft landed cost and allocates it to the lines of the receipts.
/// </summary>
/// <param name="Input">The validated fields.</param>
public sealed record CreateLandedCostCommand(LandedCostInput Input) : ICommand<LandedCostDto>, ITransactionalRequest;
