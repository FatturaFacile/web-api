// <copyright file="ListDocumentVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Handles <see cref="ListDocumentVersionsQuery"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The document access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListDocumentVersionsQueryHandler(IRepository<EmployeeDocument> documents, DocumentAccess access, IUnitOfWork unitOfWork) : IRequestHandler<ListDocumentVersionsQuery, IReadOnlyList<EmployeeDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EmployeeDocumentDto>> Handle(ListDocumentVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EmployeeDocumentDto>> HandleCoreAsync(ListDocumentVersionsQuery request, CancellationToken cancellationToken)
    {
        var document = await access.DocumentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var group = document.VersionGroupId;
        var found = await documents.ListAsync(x => x.VersionGroupId == group, cancellationToken).ConfigureAwait(false);
        await access.RecordReadAsync(document.EmployeeId, "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(x => x.Version).Select(access.View)];
    }
}
