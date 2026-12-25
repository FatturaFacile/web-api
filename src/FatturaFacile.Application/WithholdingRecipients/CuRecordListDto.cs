// <copyright file="CuRecordListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The annual records of a year.</summary>
/// <param name="TaxYear">The year.</param>
/// <param name="Records">The records.</param>
public sealed record CuRecordListDto(int TaxYear, IReadOnlyList<CuRecordDto> Records);
