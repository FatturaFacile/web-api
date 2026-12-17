// <copyright file="AddDocumentVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Handles <see cref="AddDocumentVersionCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The document access.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddDocumentVersionCommandHandler(IRepository<EmployeeDocument> documents, DocumentAccess access, ICurrentUserService currentUser, IUnitOfWork unitOfWork) : IRequestHandler<AddDocumentVersionCommand, EmployeeDocumentDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDocumentDto> Handle(AddDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDocumentDto> HandleCoreAsync(AddDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        var current = await access.DocumentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!EmployeeDocumentTypes.Versioned.Contains(current.DocumentType, StringComparer.Ordinal))
        {
            throw HrErrors.DocumentNotVersioned();
        }

        if (!current.IsCurrent)
        {
            throw HrErrors.DocumentNotLatest();
        }

        var next = new EmployeeDocument
        {
            EmployeeId = current.EmployeeId,
            DocumentType = current.DocumentType,
            Title = request.Title.Or(fallback: null) ?? current.Title,
            IssueDate = request.IssueDate.Or(fallback: null),
            ExpiryDate = request.ExpiryDate.Or(fallback: null) ?? current.ExpiryDate,
            RetentionUntil = current.RetentionUntil,
            ContainsHealthData = current.ContainsHealthData,
            IsConfidential = current.IsConfidential,
            VisibleToEmployee = current.VisibleToEmployee,
            UploadedBy = currentUser.UserId,
            Version = current.Version + 1,
            VersionGroupId = current.VersionGroupId,
            SupersedesId = current.Id,
        };
        await access.StoreAsync(next, request.File!, cancellationToken).ConfigureAwait(false);
        try
        {
            current.IsCurrent = false;
            documents.Update(current);
            await documents.AddAsync(next, cancellationToken).ConfigureAwait(false);
            await access.AppendAsync("HR_DOCUMENT_VERSION_ADDED", next, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await access.DiscardAsync(next).ConfigureAwait(false);
            throw;
        }

        return access.View(next);
    }
}
