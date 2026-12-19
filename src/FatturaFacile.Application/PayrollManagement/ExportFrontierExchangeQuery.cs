// <copyright file="ExportFrontierExchangeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the file with the data exchanged with the Italian authorities about the frontier workers of a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="Version">The version of the layout, 6.0 when none.</param>
public sealed record ExportFrontierExchangeQuery(int? Year, string? Version) : IQuery<PayrollDownloadFile>, IPayrollYearRequest;
