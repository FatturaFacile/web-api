// <copyright file="ApplyServiceLevelsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The apply service levels command.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="ServiceLevels">The service levels.</param>
public sealed record ApplyServiceLevelsCommand(Guid? WarehouseId, IReadOnlyDictionary<string, double>? ServiceLevels) : ICommand<PolicyDto>, ITransactionalRequest;
