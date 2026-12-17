// <copyright file="UploadEmployeeDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Handles <see cref="UploadEmployeeDocumentCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">The document access.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UploadEmployeeDocumentCommandHandler(IRepository<Employee> employees, IRepository<EmployeeDocument> documents, DocumentAccess access, ICurrentUserService currentUser, IUnitOfWork unitOfWork) : IRequestHandler<UploadEmployeeDocumentCommand, EmployeeDocumentDto>
{
    /// <inheritdoc/>
    public Task<EmployeeDocumentDto> Handle(UploadEmployeeDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDocumentDto> HandleCoreAsync(UploadEmployeeDocumentCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId;
        if (!await employees.AnyAsync(x => x.Id == employeeId, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.EmployeeNotFound();
        }

        var health = request.ContainsHealthData.Or(fallback: null) ?? false;
        var document = new EmployeeDocument
        {
            EmployeeId = employeeId,
            DocumentType = request.DocumentType.Value!,
            Title = request.Title.Value!,
            IssueDate = request.IssueDate.Or(fallback: null),
            ExpiryDate = request.ExpiryDate.Or(fallback: null),
            RetentionUntil = request.RetentionUntil.Or(fallback: null),
            ContainsHealthData = health,
            IsConfidential = health || (request.IsConfidential.Or(fallback: null) ?? true),
            VisibleToEmployee = request.VisibleToEmployee.Or(fallback: null) ?? false,
            UploadedBy = currentUser.UserId,
        };
        document.VersionGroupId = document.Id;
        await access.StoreAsync(document, request.File!, cancellationToken).ConfigureAwait(false);
        try
        {
            await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
            await access.AppendAsync("HR_DOCUMENT_UPLOADED", document, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await access.DiscardAsync(document).ConfigureAwait(false);
            throw;
        }

        return access.View(document);
    }
}
