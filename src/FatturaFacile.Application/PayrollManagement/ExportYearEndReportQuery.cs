// <copyright file="ExportYearEndReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Downloads the summary of a year of payroll as a CSV file.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="Version">The version of the layout (5.0 or 6.0), the default one when none.</param>
public sealed record ExportYearEndReportQuery(int? Year, string? Version) : IQuery<PayrollDownloadFile>, IPayrollYearRequest;
