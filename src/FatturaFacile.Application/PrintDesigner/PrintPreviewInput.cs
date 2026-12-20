// <copyright file="PrintPreviewInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The request of a preview.</summary>
/// <param name="DocumentId">The stored document to render, or <see langword="null"/> for the sample document.</param>
/// <param name="Language">The language of the document: it, de, fr or en.</param>
/// <param name="Format">The output format; PDF by default.</param>
/// <param name="Draft">The unsaved changes to render.</param>
public sealed record PrintPreviewInput(Guid? DocumentId, string? Language, string? Format, PrintPreviewDraftInput? Draft);
