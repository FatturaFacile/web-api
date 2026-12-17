// <copyright file="IngestTelemetryReadingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Receives one reading from a gateway or a MES.</summary>
/// <param name="Reading">The reading.</param>
public sealed record IngestTelemetryReadingCommand(TelemetryMessage Reading) : ICommand<CmmsReadingDto>;
