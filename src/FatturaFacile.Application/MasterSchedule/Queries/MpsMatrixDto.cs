// <copyright file="MpsMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The schedule matrix of a horizon.</summary>
/// <param name="Horizon">The horizon.</param>
/// <param name="Columns">The buckets.</param>
/// <param name="Rows">The items.</param>
/// <param name="Rccp">The capacity series.</param>
public sealed record MpsMatrixDto(MpsHorizonDto Horizon, IReadOnlyList<MpsColumnDto> Columns, IReadOnlyList<MpsRowDto> Rows, MpsRccpDto Rccp);
