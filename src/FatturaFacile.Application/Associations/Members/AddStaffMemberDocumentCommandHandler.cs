// <copyright file="AddStaffMemberDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="AddStaffMemberDocumentCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The private file store.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddStaffMemberDocumentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMemberDocument> documents,
    IAssociationFileStore files,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddStaffMemberDocumentCommand, MemberDocumentDto>
{
    /// <inheritdoc/>
    public Task<MemberDocumentDto> Handle(AddStaffMemberDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberDocumentDto> HandleCoreAsync(AddStaffMemberDocumentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var values = request.Fields;
        var content = request.Content!.Value;
        var (name, path) = AssociationInput.Upload(member.TenantId, $"members/{member.Id:N}", request.FileName);
        var document = new AssociationMemberDocument
        {
            MemberId = member.Id,
            Title = values.Title!,
            Category = string.IsNullOrWhiteSpace(values.Category) ? "other" : values.Category,
            ExpiresOn = AssociationInput.Day(values.ExpiresOn),
            VisibleToMember = values.VisibleToMember,
            UploadedBy = currentUser.UserId,
            OriginalName = name,
            Path = path,
            MimeType = request.ContentType,
            Size = content.Length,
        };
        await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MemberDocumentMapping.ToDto(document);
    }
}
