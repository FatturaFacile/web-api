// <copyright file="GetUnbilledSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Summarizes what a project has billed and what it still has to bill.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetUnbilledSummaryQuery(Guid ProjectId) : IQuery<UnbilledSummaryDto>;
