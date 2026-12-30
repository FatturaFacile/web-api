// <copyright file="ExportCustomPrintTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Exports a template.</summary>
/// <param name="Id">The template.</param>
public sealed record ExportCustomPrintTemplateQuery(Guid Id) : IRequest<PrintExportFile>;
