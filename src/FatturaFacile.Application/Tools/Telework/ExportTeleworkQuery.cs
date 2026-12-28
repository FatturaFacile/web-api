// <copyright file="ExportTeleworkQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Prints the telework summary of a year as a PDF with signature lines.</summary>
/// <param name="Input">The input.</param>
public sealed record ExportTeleworkQuery(TeleworkInput Input) : IRequest<LedgerExportFile>;
