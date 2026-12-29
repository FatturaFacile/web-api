// <copyright file="ExportBillingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Prints an invoice or quote; nothing is stored.</summary>
/// <param name="Tool">The tool: invoice or quote.</param>
/// <param name="Input">What was entered.</param>
public sealed record ExportBillingQuery(string Tool, BillingInput Input) : IRequest<LedgerExportFile>;
