// <copyright file="ConvertedDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The draft document a conversion created.
/// </summary>
/// <param name="Id">The document identifier.</param>
/// <param name="Number">The document number.</param>
/// <param name="LineIds">The line identifiers, in document line order.</param>
public sealed record ConvertedDocument(Guid Id, string Number, IReadOnlyList<Guid> LineIds);
