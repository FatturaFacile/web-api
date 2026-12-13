// <copyright file="CommitScanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Scanning.Sync;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Posts one step of a guided flow, once per client event.
/// </summary>
/// <param name="Event">The event.</param>
public sealed record CommitScanCommand(ScanEventInput Event) : ICommand<ScanSubmitResultDto>;
