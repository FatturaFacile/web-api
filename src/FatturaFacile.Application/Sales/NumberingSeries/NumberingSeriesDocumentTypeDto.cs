// <copyright file="NumberingSeriesDocumentTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// A document type a numbering series can be configured for.
/// </summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="DefaultPrefix">The prefix a series of the type gets when it is created without one.</param>
public sealed record NumberingSeriesDocumentTypeDto(string DocumentType, string DefaultPrefix);
