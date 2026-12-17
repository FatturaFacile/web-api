// <copyright file="TemplateStructure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>The WBS of a template.</summary>
/// <param name="Nodes">The top nodes.</param>
/// <param name="Dependencies">The links.</param>
public sealed record TemplateStructure(IReadOnlyList<TemplateNode>? Nodes, IReadOnlyList<TemplateLink>? Dependencies);
