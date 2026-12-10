// <copyright file="OptOutFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// The filters of the opt-out registry (Laravel "OptOutService::paginate"): "subject_type", "subject_id" and "active".
/// </summary>
/// <param name="SubjectType">The kind of the subject.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="Active">"true" for the objections in force, "false" for the withdrawn ones.</param>
public sealed record OptOutFilter(string? SubjectType = null, string? SubjectId = null, string? Active = null)
{
    /// <summary>Narrows a selection with the filters that were sent.</summary>
    /// <param name="query">The selection.</param>
    /// <returns>The narrowed selection.</returns>
    public IQueryable<AiOptOut> Apply(IQueryable<AiOptOut> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var narrowed = query;
        if (!string.IsNullOrWhiteSpace(SubjectType))
        {
            narrowed = narrowed.Where(o => o.SubjectType == SubjectType);
        }

        if (Guid.TryParse(SubjectId, out var subject))
        {
            narrowed = narrowed.Where(o => o.SubjectId == subject);
        }

        if (!string.IsNullOrWhiteSpace(Active) && AuditLogFilter.TryParseFlag(Active, out var active))
        {
            narrowed = active ? narrowed.Where(o => o.RevokedAt == null) : narrowed.Where(o => o.RevokedAt != null);
        }

        return narrowed;
    }
}
