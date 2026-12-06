// <copyright file="ListNumberingDocumentTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Lists the document types a numbering series can be configured for, with their default prefix
/// ("GET /api/v1/invoicing/numbering-series/document-types").
/// </summary>
public sealed record ListNumberingDocumentTypesQuery : IQuery<IReadOnlyList<NumberingSeriesDocumentTypeDto>>;
