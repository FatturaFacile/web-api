// <copyright file="SiemDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The security dashboard.</summary>
public sealed record SiemDashboardDto
{
    /// <summary>Gets the indicators.</summary>
    public SiemKpisDto? Kpis { get; init; }

    /// <summary>Gets the sign-in origins.</summary>
    public IReadOnlyList<SignInOriginDto> Origins { get; init; } = [];
}
