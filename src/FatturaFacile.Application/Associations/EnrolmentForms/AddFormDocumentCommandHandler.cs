// <copyright file="AddFormDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Handles <see cref="AddFormDocumentCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="forms">The forms.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The files.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddFormDocumentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentForm> forms,
    IRepository<AssociationEnrolmentFormDocument> documents,
    IAssociationFileStore files,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddFormDocumentCommand, EnrolmentFormDocumentDto>
{
    /// <inheritdoc/>
    public Task<EnrolmentFormDocumentDto> Handle(AddFormDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnrolmentFormDocumentDto> HandleCoreAsync(AddFormDocumentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var form = await forms.GetByIdAsync(request.FormId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Enrolment form not found.");
        var document = new AssociationEnrolmentFormDocument
        {
            FormId = form.Id,
            Title = request.Title!,
            Mode = request.Mode!,
            SortOrder = request.SortOrder ?? 0,
        };

        if (request.Content is { } content)
        {
            var name = Path.GetFileName(request.FileName ?? string.Empty);
            var extension = Path.GetExtension(name).ToLowerInvariant();
            document.OriginalName = name.Length > 255 ? name[^255..] : name;
            document.Path = $"tenants/{form.TenantId:N}/associations/forms/{form.Id:N}/{Guid.NewGuid():N}{extension}";
            await files.SaveAsync(document.Path, content, cancellationToken).ConfigureAwait(false);
        }

        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return EnrolmentFormMapping.ToDto(document);
    }
}
