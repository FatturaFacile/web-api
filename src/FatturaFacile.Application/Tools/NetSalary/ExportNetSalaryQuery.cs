// <copyright file="ExportNetSalaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Prints a net salary estimate as a PDF.</summary>
/// <param name="Input">The input.</param>
public sealed record ExportNetSalaryQuery(NetSalaryInput Input) : IRequest<LedgerExportFile>;
