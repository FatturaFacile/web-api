// <copyright file="GetMfaReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="GetMfaReportQuery"/>.
/// </summary>
/// <param name="reader">The member reader.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetMfaReportQueryHandler(MfaMemberReader reader, ITenantProvider tenantProvider) : IRequestHandler<GetMfaReportQuery, MfaReportResult>
{
    /// <inheritdoc/>
    public Task<MfaReportResult> Handle(GetMfaReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(MfaReportRowDto row, GetMfaReportQuery query) =>
        MatchesStatus(row, query.Status) && MatchesRole(row, query.Role) && MatchesSearch(row, query.Search);

    private static bool MatchesStatus(MfaReportRowDto row, string? status) =>
        status is null || string.Equals(row.Status, status, StringComparison.Ordinal);

    private static bool MatchesRole(MfaReportRowDto row, string? role) =>
        string.IsNullOrWhiteSpace(role) || string.Equals(row.Role, role, StringComparison.Ordinal);

    private static bool MatchesSearch(MfaReportRowDto row, string? search) =>
        string.IsNullOrWhiteSpace(search)
        || row.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
        || row.Email.Contains(search, StringComparison.OrdinalIgnoreCase);

    private async Task<MfaReportResult> HandleCoreAsync(GetMfaReportQuery query, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var members = await reader.ListAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var active = members.Where(m => !m.Suspended).ToList();
        var filtered = members.Where(m => Matches(m, query)).ToList();
        var items = filtered.Skip((query.Page - 1) * query.PerPage).Take(query.PerPage).ToList();
        return new MfaReportResult(items, filtered.Count, query.Page, query.PerPage, active.Count, active.Count(m => m.TwoFactorEnabled));
    }
}
