// <copyright file="AddChildcareChildDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="AddChildcareChildDocumentCommand"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="requirements">The forms.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The files.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddChildcareChildDocumentCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareDocumentRequirement> requirements,
    IRepository<ChildcareChildDocument> documents,
    ChildcareDocumentFiles files,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<AddChildcareChildDocumentCommand, ChildcareChildDocumentDto>
{
    /// <inheritdoc/>
    public Task<ChildcareChildDocumentDto> Handle(AddChildcareChildDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareChildDocumentDto> HandleCoreAsync(AddChildcareChildDocumentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var child = await children.GetByIdAsync(request.ChildId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        if (request.RequirementId is { } requirementId
            && !await requirements.AnyAsync(r => r.Id == requirementId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.UnknownReference("requirement_id");
        }

        var document = new ChildcareChildDocument
        {
            ChildId = child.Id,
            RequirementId = request.RequirementId,
            Title = request.Title!.Trim(),
            Status = ChildcareDocumentStatuses.Requested,
            UploadedBy = currentUser.UserId,
        };
        if (request.Content is { } content)
        {
            var (contentType, extension) = ChildcareDocumentFiles.Detect(content.Span)!.Value;
            document.Status = ChildcareDocumentStatuses.Returned;
            document.MimeType = contentType;
            document.FileHash = ChildcareDocumentFiles.Hash(content.Span);
            document.FilePath = $"{child.TenantId:N}/{child.Id:N}/{Guid.CreateVersion7():N}{extension}";
            await files.SaveAsync(document.FilePath, content, cancellationToken).ConfigureAwait(false);
        }

        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareChildDocumentDto>(document);
    }
}
