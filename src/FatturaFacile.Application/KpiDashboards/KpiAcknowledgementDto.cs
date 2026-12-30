// <copyright file="KpiAcknowledgementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>An acknowledged alert.</summary>
/// <param name="Id">The alert.</param>
/// <param name="Status">The status.</param>
public sealed record KpiAcknowledgementDto(Guid Id, string Status);
