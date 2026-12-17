// <copyright file="AddAuditFindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="AddAuditFindingCommand"/>.</summary>
/// <param name="book">The audits.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="findings">The findings.</param>
/// <param name="items">The checklist items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddAuditFindingCommandHandler(AuditBook book, NonconformityBook records, IRepository<QualityAuditFinding> findings, IRepository<QualityAuditChecklistItem> items, IUnitOfWork unitOfWork) : IRequestHandler<AddAuditFindingCommand, AuditFindingDto>
{
    /// <inheritdoc/>
    public Task<AuditFindingDto> Handle(AddAuditFindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditFindingDto> HandleCoreAsync(AddAuditFindingCommand request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.AuditId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(audit.Status, QualityVocabulary.InProgress, StringComparison.Ordinal))
        {
            throw QualityErrors.AuditFindingsNotOpen();
        }

        var item = request.ChecklistItemId.Value is { } itemId
            ? await book.RequireItemAsync(audit.Id, itemId, cancellationToken).ConfigureAwait(false)
            : null;
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "FND-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await findings.ListAsync(f => f.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var finding = new QualityAuditFinding
        {
            AuditId = audit.Id,
            ChecklistItemId = item?.Id,
            Number = ReturnsNumbering.Following(stem, used.Select(f => f.Number)),
            Classification = request.Classification.Value!,
            Description = request.Description.Value!,
        };

        var isNonconformity = string.Equals(finding.Classification, QualityVocabulary.MajorNc, StringComparison.Ordinal)
            || string.Equals(finding.Classification, QualityVocabulary.MinorNc, StringComparison.Ordinal);
        if (isNonconformity)
        {
            var excerpt = finding.Description.Length <= 150 ? finding.Description : finding.Description[..150];
            var title = $"Audit {audit.Number}: {excerpt}";
            var record = new QualityNonconformity
            {
                Title = title.Length <= 190 ? title : title[..190],
                Description = finding.Description,
                Source = QualityVocabulary.AuditSource,
                Severity = string.Equals(finding.Classification, QualityVocabulary.MajorNc, StringComparison.Ordinal) ? QualityVocabulary.Major : QualityVocabulary.Minor,
                AuditFindingId = finding.Id,
                OwnerId = request.OwnerId.Value,
                DetectedAt = today,
                DetectedBy = records.UserId,
            };
            await records.RegisterAsync(record, cancellationToken).ConfigureAwait(false);
            finding.NonconformityId = record.Id;
        }

        await findings.AddAsync(finding, cancellationToken).ConfigureAwait(false);
        if (item is not null && (isNonconformity || string.Equals(finding.Classification, QualityVocabulary.Observation, StringComparison.Ordinal)))
        {
            item.Result = isNonconformity ? QualityVocabulary.Nonconforming : QualityVocabulary.Observation;
            items.Update(item);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["classification"] = finding.Classification, ["nonconformity_id"] = finding.NonconformityId };
        await records.Journal.AuditAsync("QMS_AUDIT_FINDING_RAISED", nameof(QualityAuditFinding), finding.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(finding);
    }
}
