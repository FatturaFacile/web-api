// <copyright file="ListPrintBindingFieldsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Gets the tree of the data-binding fields of a document type (every type when the filter names none).</summary>
/// <param name="Filter">The filters; only the document type counts.</param>
public sealed record ListPrintBindingFieldsQuery(PrintTemplateFilter Filter) : IQuery<IReadOnlyList<PrintBindingCategoryDto>>;
