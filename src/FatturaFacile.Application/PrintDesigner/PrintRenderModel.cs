// <copyright file="PrintRenderModel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A template resolved against the data of a document: the sheet and the primitives of every page.</summary>
/// <param name="Geometry">The sheet.</param>
/// <param name="Language">The language of the document.</param>
/// <param name="Pages">The primitives of every page.</param>
public sealed record PrintRenderModel(PrintPageGeometry Geometry, string Language, IReadOnlyList<IReadOnlyList<PrintPrimitive>> Pages);
