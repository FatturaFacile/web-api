// <copyright file="CamtViewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>What the chosen files contain.</summary>
/// <param name="Statements">The statements.</param>
/// <param name="Movements">The movements of every statement, oldest first.</param>
/// <param name="SkippedFiles">The documents of archives that could not be read.</param>
public sealed record CamtViewDto(IReadOnlyList<CamtStatementDto> Statements, IReadOnlyList<CamtMovementDto> Movements, int SkippedFiles);
