// <copyright file="PostLandedCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Posts a draft landed cost: the shares are added to the receipt lines and receipts.
/// </summary>
/// <param name="Id">The landed cost.</param>
public sealed record PostLandedCostCommand(Guid Id) : ICommand<LandedCostDto>, ITransactionalRequest;
