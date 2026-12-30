// <copyright file="CertifiedMailViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Builds the views of messages and deadlines with names, labels and related rows.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="accounts">The mailboxes.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="deadlines">The deadlines.</param>
/// <param name="entities">The linkable records.</param>
/// <param name="members">The user names.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the message views.")]
public sealed class CertifiedMailViews(
    IRepository<CertifiedMessage> messages,
    IRepository<CertifiedMailAccount> accounts,
    IRepository<CertifiedMessageAttachment> attachments,
    IRepository<CertifiedReceipt> receipts,
    IRepository<LegalDeadline> deadlines,
    EntityDirectory entities,
    IMemberDirectory members,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IMapper mapper)
{
    private const int PreviewLength = 2000;

    /// <summary>The inbox rows.</summary>
    /// <param name="rows">The messages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<MessageDto>> RowsAsync(IReadOnlyList<CertifiedMessage> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return RowsCoreAsync(rows, cancellationToken);
    }

    /// <summary>The full view of a message.</summary>
    /// <param name="id">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The message does not exist.</exception>
    public async Task<MessageDetailDto> DetailAsync(Guid id, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        var view = mapper.Map<MessageDetailDto>(message);
        await FillAsync([message], [view], cancellationToken).ConfigureAwait(false);
        var proofs = (await receipts.ListAsync(r => r.MessageId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.IssuedAt).ThenBy(r => ReceiptTypes.Stage(r.ReceiptType)).ToList();
        var terms = (await deadlines.ListAsync(d => d.MessageId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(d => d.DueAt).ToList();
        var files = (await attachments.ListAsync(a => a.MessageId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.Id).ToList();
        view.Headers = CertifiedMailJson.Read(message.Headers);
        view.Daticert = CertifiedMailJson.Read(message.Daticert);
        view.Signature = CertifiedMailJson.Read(message.SignatureDetails ?? CertifiedMailJson.Write(new { Status = message.SignatureStatus }));
        view.Hashes = new HashesDto { Eml = message.EmlSha256, Postacert = message.PostacertSha256, Daticert = message.DaticertSha256, Signature = message.SignatureSha256 };
        view.Receipts = [.. proofs.Select(mapper.Map<ReceiptDto>)];
        view.Deadlines = [.. terms.Select(ToView)];
        view.Attachments = [.. files.Select(FileView)];
        view.Preservation = new PreservationDto
        {
            State = message.PreservationState,
            BatchId = message.PreservationBatchId,
            PreservedAt = message.PreservedAt,
            Hash = message.PreservationHash,
        };
        view.Timeline = Timeline(message, proofs);
        return view;
    }

    /// <summary>The view of a deadline.</summary>
    /// <param name="deadline">The deadline.</param>
    /// <returns>The view.</returns>
    public DeadlineDto ToView(LegalDeadline deadline)
    {
        ArgumentNullException.ThrowIfNull(deadline);
        var view = mapper.Map<DeadlineDto>(deadline);
        view.DaysRemaining = UrgencyLevels.DaysRemaining(clock.UtcNow, deadline.DueAt);
        return view;
    }

    private static List<TimelineStepDto> Timeline(CertifiedMessage message, List<CertifiedReceipt> proofs)
    {
        var steps = proofs.ConvertAll(r => new TimelineStepDto(StepOf(r.ReceiptType), r.IssuedAt));
        if (string.Equals(message.PreservationState, CertifiedMailVocabulary.PreservationPreserved, StringComparison.Ordinal))
        {
            steps.Add(new TimelineStepDto("preserved", message.PreservedAt));
        }

        return steps;
    }

    private static string StepOf(string receiptType) => receiptType switch
    {
        _ when ReceiptTypes.IsAcceptance(receiptType) => "accepted",
        _ when ReceiptTypes.IsDelivery(receiptType) => "delivered",
        _ when ReceiptTypes.IsFailure(receiptType) => "failed",
        _ => "read",
    };

    private static Guid? LinkOf(CertifiedMessage message, string type) => type switch
    {
        CertifiedMailVocabulary.Customer => message.CustomerId,
        CertifiedMailVocabulary.Supplier => message.SupplierId,
        CertifiedMailVocabulary.Employee => message.EmployeeId,
        CertifiedMailVocabulary.LegalCase => message.LegalCaseId,
        _ => message.ProjectId,
    };

    private async Task<IReadOnlyList<MessageDto>> RowsCoreAsync(IReadOnlyList<CertifiedMessage> rows, CancellationToken cancellationToken)
    {
        var views = rows.Select(mapper.Map<MessageDto>).ToList();
        await FillAsync(rows, views, cancellationToken).ConfigureAwait(false);
        return views;
    }

    private AttachmentDto FileView(CertifiedMessageAttachment attachment)
    {
        var file = mapper.Map<AttachmentDto>(attachment);
        file.ExtractedTextPreview = attachment.ExtractedText is { Length: > PreviewLength } text ? text[..PreviewLength] : attachment.ExtractedText;
        return file;
    }

    private async Task FillAsync(IReadOnlyList<CertifiedMessage> rows, IReadOnlyList<MessageDto> views, CancellationToken cancellationToken)
    {
        var accountIds = rows.Select(m => m.AccountId).Distinct().ToList();
        var names = (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.Name);
        var userIds = rows.Select(m => m.AssignedUserId).OfType<Guid>().Distinct().ToList();
        var users = userIds.Count == 0
            ? []
            : (await members.ListAsync(userIds, cancellationToken).ConfigureAwait(false)).ToDictionary(u => u.Id, u => u.Name);
        var ids = rows.Select(m => m.Id).ToList();
        var withFiles = (await executor.ToListAsync(
            attachments.Query().Where(a => ids.Contains(a.MessageId)).Select(a => a.MessageId).Distinct(),
            cancellationToken).ConfigureAwait(false)).ToHashSet();
        var labels = new Dictionary<string, IReadOnlyDictionary<Guid, string>>(StringComparer.Ordinal);
        foreach (var type in CertifiedMailVocabulary.EntityTypes)
        {
            var linked = rows.Select(m => LinkOf(m, type)).OfType<Guid>().Distinct().ToList();
            labels[type] = await entities.LabelsAsync(type, linked, cancellationToken).ConfigureAwait(false);
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var message = rows[index];
            var view = views[index];
            view.AccountName = names.GetValueOrDefault(message.AccountId);
            view.ToAddresses = CertifiedMailJson.ReadList(message.ToAddresses);
            view.HasAttachments = withFiles.Contains(message.Id);
            view.AssignedUser = message.AssignedUserId is { } user ? new AssignedUserDto(user, users.GetValueOrDefault(user)) : null;
            view.LinkedEntity = CertifiedMailVocabulary.EntityTypes
                .Select(type => LinkOf(message, type) is { } id && labels[type].TryGetValue(id, out var label) ? new LinkedEntityDto(type, id, label) : null)
                .FirstOrDefault(l => l is not null);
        }
    }
}
