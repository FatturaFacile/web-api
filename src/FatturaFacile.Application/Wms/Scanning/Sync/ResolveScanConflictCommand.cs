// <copyright file="ResolveScanConflictCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>The decision of a supervisor on a conflicting offline event.</summary>
/// <param name="LogId">The event.</param>
/// <param name="Action">"retry", "accept" or "discard".</param>
/// <param name="Note">The note.</param>
public sealed record ResolveScanConflictCommand(Guid LogId, string? Action, string? Note) : ICommand<ScanSyncLogDto>;
