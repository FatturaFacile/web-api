// <copyright file="RebateSettlementAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The agreement a settlement belongs to, in brief.
/// </summary>
/// <param name="Id">The agreement.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Direction">The direction.</param>
public sealed record RebateSettlementAgreementDto(
    Guid Id,
    string Code,
    string Name,
    string Direction);
