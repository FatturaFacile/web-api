// <copyright file="GetPickListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Reads the serpentine pick list of a wave.</summary>
/// <param name="WaveId">The wave.</param>
/// <param name="Format">"json" (default), "html" or "pdf".</param>
public sealed record GetPickListQuery(Guid WaveId, string? Format) : IQuery<PickListDocument>;
