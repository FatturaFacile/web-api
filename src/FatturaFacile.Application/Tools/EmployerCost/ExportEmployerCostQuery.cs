// <copyright file="ExportEmployerCostQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Prints an employer cost estimate as a PDF.</summary>
/// <param name="Input">The input.</param>
public sealed record ExportEmployerCostQuery(EmployerCostInput Input) : IRequest<LedgerExportFile>;
