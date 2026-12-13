// <copyright file="ScanCommitContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// What identifies a committed step.
/// </summary>
/// <param name="DeviceUid">The device.</param>
/// <param name="ClientEventUuid">The client event.</param>
/// <param name="EventId">The ledger record, used as the origin of stock movements.</param>
public sealed record ScanCommitContext(string DeviceUid, string ClientEventUuid, Guid EventId);
