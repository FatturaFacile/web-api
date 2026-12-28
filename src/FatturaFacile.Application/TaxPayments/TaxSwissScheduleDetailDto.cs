// <copyright file="TaxSwissScheduleDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A plan with its open issues.</summary>
/// <param name="Schedule">The plan.</param>
/// <param name="Issues">The issues.</param>
public sealed record TaxSwissScheduleDetailDto(TaxSwissScheduleDto Schedule, IReadOnlyList<TaxF24IssueDto> Issues);
