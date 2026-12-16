// <copyright file="DunningTemplateText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>A default notice text.</summary>
/// <param name="Code">The code.</param>
/// <param name="Locale">The language.</param>
/// <param name="Jurisdiction">The jurisdiction, or <see langword="null"/> for any.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The body.</param>
public sealed record DunningTemplateText(string Code, string Locale, string? Jurisdiction, string Subject, string Body);
