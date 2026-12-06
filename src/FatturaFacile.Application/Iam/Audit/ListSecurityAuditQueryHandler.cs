// <copyright file="ListSecurityAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Handles <see cref="ListSecurityAuditQuery"/>: the entries of the active tenant, newest first, with the display data of
/// the users they are about.
/// </summary>
/// <param name="entries">The audit repository.</param>
/// <param name="directory">The account directory.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListSecurityAuditQueryHandler(IRepository<SecurityAuditEntry> entries, IMfaDirectory directory, IQueryExecutor executor)
    : IRequestHandler<ListSecurityAuditQuery, SecurityAuditPage>
{
    /// <inheritdoc/>
    public Task<SecurityAuditPage> Handle(ListSecurityAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SecurityAuditEventDto ToDto(SecurityAuditEntry entry, IReadOnlyDictionary<Guid, MfaAccount> accounts) => new()
    {
        Id = entry.Id,
        OccurredAt = entry.OccurredAt,
        TenantId = entry.TenantId,
        UserId = entry.SubjectUserId,
        ActorUserId = entry.ActorUserId,
        User = entry.SubjectUserId is { } id && accounts.TryGetValue(id, out var account) ? new SecurityAuditEventDto.AuditUser(account.Id, account.Name, account.Email) : null,
        EventType = entry.EventType,
        Category = SecurityAuditEvents.CategoryOf(entry.EventType),
        TranslationKey = "security_audit.events." + entry.EventType,
        Status = entry.Status,
        IpAddress = entry.IpAddress,
        UserAgent = entry.UserAgent,
        AuthMethod = entry.AuthMethod,
        MfaMethod = entry.MfaMethod,
        Reason = entry.Reason,
    };

    private async Task<SecurityAuditPage> HandleCoreAsync(ListSecurityAuditQuery query, CancellationToken cancellationToken)
    {
        var source = entries.Query();
        if (query.From is { } from)
        {
            source = source.Where(e => e.OccurredAt >= from);
        }

        if (query.To is { } to)
        {
            source = source.Where(e => e.OccurredAt <= to);
        }

        if (query.SubjectUserId is { } subject)
        {
            source = source.Where(e => e.SubjectUserId == subject);
        }

        if (!string.IsNullOrWhiteSpace(query.EventType))
        {
            var types = query.EventType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            source = source.Where(e => types.Contains(e.EventType));
        }

        if (query.Status is not null)
        {
            source = source.Where(e => e.Status == query.Status);
        }

        if (query.AuthMethod is not null)
        {
            source = source.Where(e => e.AuthMethod == query.AuthMethod);
        }

        var total = await executor.CountAsync(source, cancellationToken).ConfigureAwait(false);
        var rows = await executor
            .ToListAsync(source.OrderByDescending(e => e.OccurredAt).ThenByDescending(e => e.Sequence).Skip((query.Page - 1) * query.PerPage).Take(query.PerPage), cancellationToken)
            .ConfigureAwait(false);
        var ids = rows.Where(e => e.SubjectUserId is not null).Select(e => e.SubjectUserId!.Value).Distinct().ToList();
        var accounts = (await directory.ListAsync(ids, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        return new SecurityAuditPage([.. rows.Select(e => ToDto(e, accounts))], total, query.Page, query.PerPage);
    }
}
