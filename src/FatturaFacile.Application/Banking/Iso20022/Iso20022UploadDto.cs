// <copyright file="Iso20022UploadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// The outcome of an ISO 20022 upload ("POST /api/v1/banking/iso20022/upload"): the stored statement of a camt file or the summary
/// of a pain.002 status report.
/// </summary>
/// <param name="Type">The kind of file: "statement" or "status_report".</param>
/// <param name="Statement">The stored statement with its lines, for a camt file.</param>
/// <param name="StatusReport">The summary of the report, for a pain.002 file.</param>
public sealed record Iso20022UploadDto(string Type, BankStatementDto? Statement, Pain002ReportDto? StatusReport);
