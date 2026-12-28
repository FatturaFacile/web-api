// <copyright file="GetWorkspaceStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The integrations of the company and the accounts and calendars of the member.</summary>
public sealed record GetWorkspaceStatusQuery : IRequest<WorkspaceStatusDto>;
