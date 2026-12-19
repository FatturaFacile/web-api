// <copyright file="RequestApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="RequestApprovalCommand"/>.</summary>
/// <param name="requests">The approval requests.</param>
/// <param name="templates">The approval templates.</param>
/// <param name="steps">The steps of the templates.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versions">The versions.</param>
/// <param name="presenter">The approval presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestApprovalCommandHandler(
    IRepository<DmsApprovalRequest> requests,
    IRepository<DmsApprovalTemplate> templates,
    IRepository<DmsApprovalTemplateStep> steps,
    DmsAccess access,
    DmsDocumentFinder finder,
    IRepository<DmsDocumentVersion> versions,
    DmsApprovalPresenter presenter,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestApprovalCommand, DmsApprovalRequestDto>
{
    /// <inheritdoc/>
    public Task<DmsApprovalRequestDto> Handle(RequestApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsApprovalRequestDto> HandleCoreAsync(RequestApprovalCommand command, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(command.DocumentId, viewer, cancellationToken).ConfigureAwait(false);
        var templateId = command.TemplateId!.Value;
        var template = await templates.GetByIdAsync(templateId, cancellationToken).ConfigureAwait(false);
        if (template is not { IsActive: true }
            || (template.DocumentType is not null && !string.Equals(template.DocumentType, document.DocumentType, StringComparison.Ordinal)))
        {
            throw DmsDocumentErrors.TemplateInvalid();
        }

        var stepCount = await steps.CountAsync(s => s.TemplateId == templateId, cancellationToken).ConfigureAwait(false);
        if (stepCount == 0)
        {
            throw DmsDocumentErrors.TemplateInvalid();
        }

        var version = (await versions.ListAsync(v => v.DocumentId == document.Id && v.VersionNumber == document.CurrentVersion, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault() ?? throw DmsDocumentErrors.NothingToApprove();
        if (await requests.AnyAsync(r => r.DocumentId == document.Id && r.Status == DmsApprovalStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw DmsDocumentErrors.ApprovalAlreadyPending();
        }

        var approval = new DmsApprovalRequest
        {
            DocumentId = document.Id,
            DocumentVersionId = version.Id,
            TemplateId = templateId,
            TemplateName = template.Name,
            Status = DmsApprovalStatuses.Pending,
            CurrentStep = 1,
            TotalSteps = stepCount,
            RequestedBy = viewer.UserId,
            Note = command.Note,
        };
        await requests.AddAsync(approval, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            DmsAudit.ApprovalRequested,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["template"] = template.Name, ["version"] = version.VersionNumber, ["steps"] = stepCount },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([approval], withDecisions: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
