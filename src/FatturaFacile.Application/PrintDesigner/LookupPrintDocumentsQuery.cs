// <copyright file="LookupPrintDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the stored documents of a type that a designer can pick for a preview; none without a type.</summary>
/// <param name="Filter">The filters; the document type and the search count.</param>
public sealed record LookupPrintDocumentsQuery(PrintTemplateFilter Filter) : IQuery<IReadOnlyList<PrintDocumentLookupItemDto>>;
