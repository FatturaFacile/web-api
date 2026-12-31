// <copyright file="ListCuRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Lists the annual records of a tax year.</summary>
/// <param name="TaxYear">The year; the current one when not set.</param>
public sealed record ListCuRecordsQuery(int? TaxYear) : IRequest<CuRecordListDto>;
