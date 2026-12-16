// <copyright file="ListBudgetAuditEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Audit;

/// <summary>Lists the audit trail of a version, newest first.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListBudgetAuditEventsQuery(Guid VersionId, GridRequest Grid) : IQuery<GridResult<BudgetAuditEventDto>>;
