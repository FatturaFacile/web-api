// <copyright file="RenderLetterPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Renders a preview as a letter.</summary>
/// <param name="Input">The preview.</param>
public sealed record RenderLetterPdfQuery(TemplatePreviewInput Input) : IRequest<LetterPdf>;
