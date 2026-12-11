// <copyright file="ContractVersionDiffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// The line difference between two versions of a contract text (Laravel "RedliningService::compare").
/// </summary>
/// <param name="From">The number of the older version.</param>
/// <param name="To">The number of the newer version.</param>
/// <param name="Added">The number of lines that were added.</param>
/// <param name="Removed">The number of lines that were removed.</param>
/// <param name="Lines">The lines in reading order.</param>
public sealed record ContractVersionDiffDto(int From, int To, int Added, int Removed, IReadOnlyList<ContractDiffLineDto> Lines);
