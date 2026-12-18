// <copyright file="ListOwnDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="ListOwnDocumentsQuery"/>.</summary>
/// <param name="own">The own record.</param>
/// <param name="documents">The documents.</param>
/// <param name="access">The document access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListOwnDocumentsQueryHandler(OwnEmployee own, IRepository<EmployeeDocument> documents, DocumentAccess access, IUnitOfWork unitOfWork) : IRequestHandler<ListOwnDocumentsQuery, IReadOnlyList<EmployeeDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EmployeeDocumentDto>> Handle(ListOwnDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<EmployeeDocumentDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = (await own.GetAsync(cancellationToken).ConfigureAwait(false)).Id;
        var found = await documents.ListAsync(x => x.EmployeeId == id && x.VisibleToEmployee, cancellationToken).ConfigureAwait(false);
        await access.RecordReadAsync(id, "viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(x => x.CreatedAt).Select(access.View)];
    }
}
