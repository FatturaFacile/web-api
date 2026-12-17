// <copyright file="RecordCmmsReadingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Records a reading typed by an operator.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="Reading">The reading.</param>
public sealed record RecordCmmsReadingCommand(Guid AssetId, TelemetryMessage Reading) : ICommand<CmmsReadingDto>;
