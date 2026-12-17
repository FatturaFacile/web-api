// <copyright file="BaselineScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Projects;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Freezes the planned dates of a project and of its tasks as the schedule baseline.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record BaselineScheduleCommand(Guid ProjectId) : ICommand<ProjectDto>, ITransactionalRequest;
