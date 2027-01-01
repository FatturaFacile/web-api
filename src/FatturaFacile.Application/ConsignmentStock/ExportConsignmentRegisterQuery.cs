// <copyright file="ExportConsignmentRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Exports the register.
/// </summary>
/// <param name="Filter">The filters.</param>
/// <param name="Format">"csv" or "pdf".</param>
public sealed record ExportConsignmentRegisterQuery(
    ListConsignmentRegisterQuery Filter,
    string? Format)
    : IRequest<LedgerExportFile>;
