// <copyright file="SupplierDocumentHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer side of supplier documents.</summary>
/// <param name="submissions">The documents.</param>
/// <param name="requirements">The requirements.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="intake">The intake.</param>
/// <param name="reader">The reader.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="files">The file store.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class SupplierDocumentHandlers(
    IRepository<SupplierDocumentSubmission> submissions,
    IRepository<SupplierDocumentRequirement> requirements,
    IRepository<Supplier> suppliers,
    SupplierDocumentIntake intake,
    SupplierOnboardingReader reader,
    SupplierActivityRecorder activity,
    IPortalAttachmentStore files,
    IRepository<SupplierPortalOnboarding> onboardings,
    SupplierPortalContext context)
    : IRequestHandler<ListDocumentSubmissionsQuery, GridPagedResult<DocumentSubmissionDto>>,
      IRequestHandler<StoreSupplierDocumentCommand, DocumentSubmissionDto>,
      IRequestHandler<ReviewSupplierDocumentCommand, DocumentSubmissionDto>,
      IRequestHandler<GetSupplierDocumentFileQuery, SupplierDocumentFile>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<DocumentSubmissionDto>> Handle(ListDocumentSubmissionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = submissions.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(s => s.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(s => s.Status == request.Status);
        }

        if (request.RequirementId is { } requirementId)
        {
            query = query.Where(s => s.RequirementId == requirementId);
        }

        if (request.ExpiringWithinDays is { } days)
        {
            var limit = DateOnly.FromDateTime(context.Now).AddDays(Math.Clamp(days, 0, 3650));
            query = query.Where(s => s.ExpiresAt != null && s.ExpiresAt <= limit);
        }

        return context.Paging.PageAsync<SupplierDocumentSubmission, DocumentSubmissionDto>(
            query.OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id),
            request.Page,
            request.PerPage,
            async rows =>
            {
                var known = (await requirements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
                var ids = rows.Select(s => s.SupplierId).ToList();
                var names = (await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
                var opened = (await onboardings.ListAsync(o => ids.Contains(o.SupplierId), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.SupplierId, o => (Guid?)o.Id);
                return [.. rows.Select(s => reader.ToDto(s, known.GetValueOrDefault(s.RequirementId)) with { SupplierName = names.GetValueOrDefault(s.SupplierId), OnboardingId = opened.GetValueOrDefault(s.SupplierId) })];
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DocumentSubmissionDto> Handle(StoreSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DocumentSubmissionDto> Handle(ReviewSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierDocumentFile> Handle(GetSupplierDocumentFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentSubmissionDto> HandleCoreAsync(StoreSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(request.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        var (submission, requirement) = await intake.AddAsync(supplier, request.Document, SupplierPortalVocabulary.InternalChannel, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(supplier.Id, "DOCUMENT_STORED", "document", submission.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reader.ToDto(submission, requirement);
    }

    private async Task<DocumentSubmissionDto> HandleCoreAsync(ReviewSupplierDocumentCommand request, CancellationToken cancellationToken)
    {
        var submission = await SubmissionAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(submission.Status, SupplierPortalVocabulary.Submitted, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("already_decided", "status", "The document has already been decided.");
        }

        submission.Status = request.Accept ? SupplierPortalVocabulary.Accepted : SupplierPortalVocabulary.Rejected;
        submission.RejectionReason = request.Accept ? null : request.Reason;
        submission.ReviewedAt = context.Now;
        submission.ReviewedBy = context.UserId;
        submission.ReviewerNotes = request.ReviewerNotes;
        if (request.Accept)
        {
            submission.Reference = request.Details?.Reference ?? submission.Reference;
            submission.IssuedAt = request.Details?.IssuedAt ?? submission.IssuedAt;
            submission.ExpiresAt = request.Details?.ExpiresAt ?? submission.ExpiresAt;
            await SupersedeAsync(submission, cancellationToken).ConfigureAwait(false);
        }

        submissions.Update(submission);
        await activity.BuyerAsync(submission.SupplierId, request.Accept ? "DOCUMENT_ACCEPTED" : "DOCUMENT_REJECTED", "document", submission.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var requirement = await requirements.GetByIdAsync(submission.RequirementId, cancellationToken).ConfigureAwait(false);
        return reader.ToDto(submission, requirement) with { ReviewerNotes = submission.ReviewerNotes };
    }

    private async Task<SupplierDocumentFile> HandleCoreAsync(GetSupplierDocumentFileQuery request, CancellationToken cancellationToken)
    {
        var submission = await SubmissionAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = submission.FilePath is null ? null : await files.ReadAsync(submission.FilePath, cancellationToken).ConfigureAwait(false);
        return content is null
            ? throw SupplierPortalErrors.Missing("document_file")
            : new SupplierDocumentFile(content, submission.MimeType ?? "application/octet-stream", submission.OriginalName ?? "document");
    }

    private async Task SupersedeAsync(SupplierDocumentSubmission accepted, CancellationToken cancellationToken)
    {
        var older = await submissions.ListAsync(
            s => s.SupplierId == accepted.SupplierId && s.RequirementId == accepted.RequirementId && s.Status == SupplierPortalVocabulary.Accepted && s.Id != accepted.Id,
            cancellationToken).ConfigureAwait(false);
        foreach (var document in older)
        {
            document.Status = SupplierPortalVocabulary.Superseded;
            submissions.Update(document);
        }
    }

    private async Task<SupplierDocumentSubmission> SubmissionAsync(Guid id, CancellationToken cancellationToken) =>
        await submissions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("document");
}
