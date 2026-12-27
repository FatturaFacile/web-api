// <copyright file="ListWorkspaceChannelsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The channels of a workspace that can receive the alerts.</summary>
/// <param name="Id">The integration.</param>
public sealed record ListWorkspaceChannelsQuery(Guid Id) : IRequest<IReadOnlyList<WorkspaceChannelDto>>;
