// <copyright file="StatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A statement of the database statistics.</summary>
/// <param name="Query">The normalized statement.</param>
/// <param name="Calls">The executions.</param>
/// <param name="MeanMs">The average duration.</param>
/// <param name="TotalMs">The total duration.</param>
/// <param name="Rows">The rows.</param>
public sealed record StatementDto(string Query, long Calls, double MeanMs, double TotalMs, long Rows);
