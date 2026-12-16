// <copyright file="ShortfallPreview.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The book stock of a bin and the correction a short pick would post.</summary>
/// <param name="OnHand">The book stock of the bin.</param>
/// <param name="Reserved">The units reserved in the bin.</param>
/// <param name="Adjustment">The units the correction would take off.</param>
public sealed record ShortfallPreview(decimal OnHand, decimal Reserved, decimal Adjustment);
