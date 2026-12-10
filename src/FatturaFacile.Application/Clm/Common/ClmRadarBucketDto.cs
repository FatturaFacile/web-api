// <copyright file="ClmRadarBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// One bucket of the cancellation notice radar.
/// </summary>
/// <param name="Count">The number of contracts.</param>
/// <param name="TotalValue">The sum of their values, as a decimal string with two decimals.</param>
/// <param name="Contracts">The contracts, the nearest deadline first.</param>
public sealed record ClmRadarBucketDto(int Count, string TotalValue, IReadOnlyList<ClmRadarContractDto> Contracts);
