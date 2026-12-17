// <copyright file="CreateProjectFromTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Projects;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Opens a project with the WBS of a template.</summary>
/// <param name="TemplateId">The template.</param>
/// <param name="Project">The project data; name, end and contract value default to the template.</param>
public sealed record CreateProjectFromTemplateCommand(Guid? TemplateId, CreateProjectCommand Project) : ICommand<ProjectDto>, ITransactionalRequest;
