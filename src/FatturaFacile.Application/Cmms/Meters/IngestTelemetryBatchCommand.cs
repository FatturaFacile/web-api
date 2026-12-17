// <copyright file="IngestTelemetryBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Receives a batch of readings, each accepted or rejected on its own.</summary>
/// <param name="Readings">The readings.</param>
public sealed record IngestTelemetryBatchCommand(IReadOnlyList<TelemetryMessage>? Readings) : ICommand<TelemetryBatchDto>;
