// <copyright file="RebateAgreementCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The agreements counted by status.
/// </summary>
/// <param name="Total">The number of agreements.</param>
/// <param name="ByStatus">The number of agreements per status.</param>
public sealed record RebateAgreementCountsDto(
    int Total,
    IReadOnlyDictionary<string, int> ByStatus);
