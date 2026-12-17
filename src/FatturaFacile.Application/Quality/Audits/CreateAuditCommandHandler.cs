// <copyright file="CreateAuditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="CreateAuditCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="audits">The audit repository.</param>
/// <param name="items">The checklist items.</param>
/// <param name="records">The calendar and the audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateAuditCommandHandler(AuditBook book, IRepository<QualityAudit> audits, IRepository<QualityAuditChecklistItem> items, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<CreateAuditCommand, AuditDto>
{
    /// <inheritdoc/>
    public Task<AuditDto> Handle(CreateAuditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditDto> HandleCoreAsync(CreateAuditCommand request, CancellationToken cancellationToken)
    {

        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "AUD-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await audits.ListAsync(a => a.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var audit = new QualityAudit
        {
            Number = ReturnsNumbering.Following(stem, used.Select(a => a.Number)),
            Title = request.Title.Value!,
            Scope = request.Scope.Value,
            AuditType = request.AuditType.Value ?? QualityVocabulary.InternalAudit,
            PlannedDate = request.PlannedDate.Value!.Value,
            LeadAuditorId = request.LeadAuditorId.Value,
            Auditee = request.Auditee.Value,
        };
        await audits.AddAsync(audit, cancellationToken).ConfigureAwait(false);

        var checklist = request.Checklist.Value ?? [];
        var added = new List<QualityAuditChecklistItem>(checklist.Count);
        foreach (var line in checklist)
        {
            var item = new QualityAuditChecklistItem { AuditId = audit.Id, Position = added.Count + 1, Clause = line.Clause, Requirement = line.Requirement! };
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            added.Add(item);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["planned_date"] = audit.PlannedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["checklist_items"] = added.Count,
        };
        await records.Journal.AuditAsync("QMS_AUDIT_PLANNED", nameof(QualityAudit), audit.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Summarize(audit) with { Checklist = [.. added.Select(book.Describe)], Findings = [] };
    }
}
