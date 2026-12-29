// <copyright file="ExportLetterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Prints a letter; nothing is stored.</summary>
/// <param name="Input">What was entered.</param>
public sealed record ExportLetterQuery(LetterInput Input) : IRequest<LedgerExportFile>;
