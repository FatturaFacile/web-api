// <copyright file="RecordPlantMeterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Updates the running hours and cycles of an asset; they can only grow.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="OperatingHours">The running hours.</param>
/// <param name="CycleCount">The cycle count.</param>
/// <param name="ReadAt">When they were read.</param>
/// <param name="Notes">The notes.</param>
public sealed record RecordPlantMeterCommand(Guid AssetId, Optional<decimal?> OperatingHours, Optional<int?> CycleCount, Optional<DateTime?> ReadAt, Optional<string?> Notes) : ICommand<PlantAssetDto>, ITransactionalRequest;
