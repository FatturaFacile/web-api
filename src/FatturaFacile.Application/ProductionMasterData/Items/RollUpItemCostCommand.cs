// <copyright file="RollUpItemCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Rolls up and stores the standard cost of an item and its made components.</summary>
/// <param name="Id">The item.</param>
/// <param name="Date">The effective date, today when null.</param>
public sealed record RollUpItemCostCommand(Guid Id, string? Date) : ICommand<ItemCostDto>, ITransactionalRequest;
