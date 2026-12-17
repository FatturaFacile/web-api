// <copyright file="MesBoardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The operator board of a work center.</summary>
public sealed record MesBoardDto
{
    /// <summary>Gets the server time.</summary>
    public DateTime ServerTime { get; init; }

    /// <summary>Gets the work center.</summary>
    public MesWorkCenterRefDto WorkCenter { get; init; } = new();

    /// <summary>Gets the phases being worked.</summary>
    public IReadOnlyList<MesPhaseDto> Phases { get; init; } = [];

    /// <summary>Gets the operations nobody took over.</summary>
    public IReadOnlyList<MesPhaseDto> Available { get; init; } = [];
}
