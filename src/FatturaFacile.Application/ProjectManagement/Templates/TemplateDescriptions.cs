// <copyright file="TemplateDescriptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Describes stored templates.</summary>
public static class TemplateDescriptions
{
    /// <summary>Describes.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The description.</returns>
    public static ProjectTemplateDto Describe(PrjTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        var structure = TemplateStructures.Parse(template.Structure);
        return new ProjectTemplateDto
        {
            Id = template.Id,
            Code = template.Code,
            Name = template.Name,
            Description = template.Description,
            IsActive = template.IsActive,
            NodeCount = TemplateStructures.Count(structure?.Nodes),
            DependencyCount = structure?.Dependencies?.Count ?? 0,
        };
    }
}
