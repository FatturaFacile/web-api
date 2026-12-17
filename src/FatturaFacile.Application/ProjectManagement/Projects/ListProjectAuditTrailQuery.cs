// <copyright file="ListProjectAuditTrailQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Lists the audit trail of a project, newest first.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="EventType">The event.</param>
public sealed record ListProjectAuditTrailQuery(Guid ProjectId, GridRequest Grid, string? EventType) : IRequest<GridResult<ProjectAuditEntryDto>>;
