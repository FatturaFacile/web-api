// <copyright file="GetWbsBreakdownQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Reads the WBS tree of a project with the figures of its latest snapshot.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetWbsBreakdownQuery(Guid ProjectId) : IQuery<IReadOnlyDictionary<string, object?>>;
