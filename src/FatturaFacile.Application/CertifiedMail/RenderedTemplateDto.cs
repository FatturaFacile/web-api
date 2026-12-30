// <copyright file="RenderedTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>A template filled in with the data of an act.</summary>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The body.</param>
/// <param name="Variables">The values used, by placeholder.</param>
public sealed record RenderedTemplateDto(string Subject, string Body, IReadOnlyDictionary<string, string> Variables);
