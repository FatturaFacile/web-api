// <copyright file="ExportPagoPaDebtPositionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Exports the debt positions of the company to a spreadsheet file.</summary>
public sealed record ExportPagoPaDebtPositionsQuery : IRequest<PagoPaExportFile>;
