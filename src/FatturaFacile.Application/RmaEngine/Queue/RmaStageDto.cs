// <copyright file="RmaStageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// One stage of the KPI strip of the workbench: how many returns wait in it and how many wait for too long.
/// </summary>
/// <param name="Count">The returns in the stage.</param>
/// <param name="Overdue">The returns requested more than five days ago.</param>
public sealed record RmaStageDto(int Count, int Overdue);
