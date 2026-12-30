// <copyright file="PreviewTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Renders a saved template or a text being typed.</summary>
/// <param name="Input">The preview.</param>
public sealed record PreviewTemplateQuery(TemplatePreviewInput Input) : IRequest<TemplatePreviewDto>;
