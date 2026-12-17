// <copyright file="ImportMpsDemandCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Imports the forecasts and confirmed orders into the buckets of a horizon.</summary>
/// <param name="HorizonId">The horizon.</param>
/// <param name="Source">The forecast source.</param>
/// <param name="SyncOnHand">Whether to refresh the opening stock.</param>
/// <param name="Recalculate">Whether to recalculate.</param>
public sealed record ImportMpsDemandCommand(Guid HorizonId, string? Source, bool SyncOnHand, bool Recalculate) : ICommand<MpsImportResultDto>, ITransactionalRequest;
