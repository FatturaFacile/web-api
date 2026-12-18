// <copyright file="GetClosureChecksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>Lists what prevents the closure of a project and what deserves attention.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetClosureChecksQuery(Guid ProjectId) : IQuery<ClosureChecksDto>;
