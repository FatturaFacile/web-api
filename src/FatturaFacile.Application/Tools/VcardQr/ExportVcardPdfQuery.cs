// <copyright file="ExportVcardPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Prints business cards; nothing is stored.</summary>
/// <param name="Input">The card and how to print it.</param>
public sealed record ExportVcardPdfQuery(VcardPdfInput Input) : IRequest<LedgerExportFile>;
