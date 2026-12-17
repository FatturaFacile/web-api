// <copyright file="AuditBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Finds and describes the audits.</summary>
/// <param name="audits">The audits.</param>
/// <param name="items">The checklist items.</param>
/// <param name="findings">The findings.</param>
/// <param name="journal">The audit ledger.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AuditBook(
    IRepository<QualityAudit> audits,
    IRepository<QualityAuditChecklistItem> items,
    IRepository<QualityAuditFinding> findings,
    NonconformityJournal journal,
    IMapper mapper)
{
    /// <summary>Finds an audit.</summary>
    /// <param name="id">The audit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored audit.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The audit does not exist.</exception>
    public async Task<QualityAudit> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await audits.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.AuditNotFound();

    /// <summary>Finds a checklist item of an audit.</summary>
    /// <param name="auditId">The audit.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored item.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The item is not part of the audit.</exception>
    public async Task<QualityAuditChecklistItem> RequireItemAsync(Guid auditId, Guid itemId, CancellationToken cancellationToken) =>
        await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) is { } item && item.AuditId == auditId
            ? item
            : throw QualityErrors.AuditItemNotFound();

    /// <summary>Describes a checklist item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The description.</returns>
    public AuditChecklistItemDto Describe(QualityAuditChecklistItem item) => mapper.Map<AuditChecklistItemDto>(item);

    /// <summary>Describes a finding.</summary>
    /// <param name="finding">The finding.</param>
    /// <returns>The description.</returns>
    public AuditFindingDto Describe(QualityAuditFinding finding) => mapper.Map<AuditFindingDto>(finding);

    /// <summary>Describes an audit without its checklist and findings.</summary>
    /// <param name="audit">The audit.</param>
    /// <returns>The description.</returns>
    public AuditDto Summarize(QualityAudit audit) => mapper.Map<AuditDto>(audit);

    /// <summary>Describes an audit with its stored checklist and findings.</summary>
    /// <param name="audit">The audit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<AuditDto> DescribeAsync(QualityAudit audit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(audit);
        return DescribeCoreAsync(audit, cancellationToken);
    }

    /// <summary>Moves an audit between statuses and records the move in the audit ledger.</summary>
    /// <param name="audit">The audit.</param>
    /// <param name="from">The statuses the move starts from.</param>
    /// <param name="to">The new status.</param>
    /// <param name="ledgerAction">The ledger action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The audit is not in an expected status.</exception>
    public Task MoveAsync(QualityAudit audit, IReadOnlyList<string> from, string to, string ledgerAction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(audit);
        ArgumentNullException.ThrowIfNull(from);
        return MoveCoreAsync(audit, from, to, ledgerAction, cancellationToken);
    }

    private async Task<AuditDto> DescribeCoreAsync(QualityAudit audit, CancellationToken cancellationToken)
    {
        var id = audit.Id;
        var checklist = await items.ListAsync(i => i.AuditId == id, cancellationToken).ConfigureAwait(false);
        var raised = await findings.ListAsync(f => f.AuditId == id, cancellationToken).ConfigureAwait(false);
        return Summarize(audit) with
        {
            Checklist = [.. checklist.OrderBy(i => i.Position).Select(Describe)],
            Findings = [.. raised.OrderBy(f => f.Number, StringComparer.Ordinal).Select(Describe)],
        };
    }

    private Task MoveCoreAsync(QualityAudit audit, IReadOnlyList<string> from, string to, string ledgerAction, CancellationToken cancellationToken)
    {
        if (!from.Contains(audit.Status, StringComparer.Ordinal))
        {
            throw QualityErrors.AuditStatusExpected(audit.Status, string.Join(" / ", from));
        }

        audit.Status = to;
        audits.Update(audit);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["to"] = to };
        return journal.AuditAsync(ledgerAction, nameof(QualityAudit), audit.Id, details, cancellationToken);
    }
}
