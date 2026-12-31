// <copyright file="RenderedTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A filled-in template.</summary>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
public sealed record RenderedTemplateDto(string? Subject, string Body);
