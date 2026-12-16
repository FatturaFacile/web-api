// <copyright file="SyncDriverVolumesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Pulls the driver volumes of a period from the other modules into the activity pools.</summary>
/// <param name="PeriodYear">The year.</param>
/// <param name="PeriodMonth">The month.</param>
public sealed record SyncDriverVolumesCommand(Optional<int?> PeriodYear, Optional<int?> PeriodMonth) : ICommand<SyncDriversResultDto>, ITransactionalRequest;
