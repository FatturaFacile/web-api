// <copyright file="CmmsScheduleSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Schedules;

/// <summary>The outcome of a daily run.</summary>
/// <param name="WorkOrders">The generated work orders.</param>
/// <param name="Reorders">The raised reorder requests.</param>
public sealed record CmmsScheduleSummaryDto(int WorkOrders, int Reorders);
