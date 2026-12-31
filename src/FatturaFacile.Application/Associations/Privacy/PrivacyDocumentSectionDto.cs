// <copyright file="PrivacyDocumentSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>A section of a generated data protection document.</summary>
/// <param name="Heading">The heading.</param>
/// <param name="Text">The text.</param>
public sealed record PrivacyDocumentSectionDto(string Heading, string Text);
