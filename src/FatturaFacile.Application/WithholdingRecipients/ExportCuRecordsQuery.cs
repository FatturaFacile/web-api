// <copyright file="ExportCuRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Exports the annual records of a tax year as CSV.</summary>
/// <param name="TaxYear">The year.</param>
public sealed record ExportCuRecordsQuery(int? TaxYear) : IRequest<WithholdingExportFile>;
