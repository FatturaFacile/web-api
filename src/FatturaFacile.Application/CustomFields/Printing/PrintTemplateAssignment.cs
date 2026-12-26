// <copyright file="PrintTemplateAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The template now chosen for a document.</summary>
/// <param name="PrintTemplateId">The template, or <see langword="null"/>.</param>
public sealed record PrintTemplateAssignment(Guid? PrintTemplateId);
