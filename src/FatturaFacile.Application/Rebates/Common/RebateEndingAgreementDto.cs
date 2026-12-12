// <copyright file="RebateEndingAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// An active agreement about to end.
/// </summary>
/// <param name="Id">The agreement.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="EndsOn">The last day of the agreement.</param>
public sealed record RebateEndingAgreementDto(
    Guid Id,
    string Code,
    string Name,
    DateOnly EndsOn);
