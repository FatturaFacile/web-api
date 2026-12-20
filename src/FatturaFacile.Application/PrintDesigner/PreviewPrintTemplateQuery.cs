// <copyright file="PreviewPrintTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Renders a template, with unsaved changes, in an output format.</summary>
/// <param name="Id">The template.</param>
/// <param name="Input">The request.</param>
public sealed record PreviewPrintTemplateQuery(Guid Id, PrintPreviewInput Input) : IQuery<PrintPreviewDto>;
