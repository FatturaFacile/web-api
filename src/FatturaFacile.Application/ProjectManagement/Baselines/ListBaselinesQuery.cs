// <copyright file="ListBaselinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Lists the baselines of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record ListBaselinesQuery(Guid ProjectId) : IRequest<IReadOnlyList<WbsBaselineDto>>;
