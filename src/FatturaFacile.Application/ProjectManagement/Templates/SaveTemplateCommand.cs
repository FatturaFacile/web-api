// <copyright file="SaveTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Saves a template from a structure or from the WBS of a project.</summary>
public sealed record SaveTemplateCommand : ICommand<ProjectTemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the project whose WBS is captured.</summary>
    public Optional<Guid?> SourceProjectId { get; init; }

    /// <summary>Gets the structure as JSON.</summary>
    public string? Structure { get; init; }
}
