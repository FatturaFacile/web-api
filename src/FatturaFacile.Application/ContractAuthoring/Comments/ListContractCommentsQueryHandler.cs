// <copyright file="ListContractCommentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Handles <see cref="ListContractCommentsQuery"/>: the version must exist in the company.
/// </summary>
/// <param name="versions">The document versions.</param>
/// <param name="comments">The review comments.</param>
public sealed class ListContractCommentsQueryHandler(IRepository<ContractDocumentVersion> versions, IRepository<ContractComment> comments)
    : IRequestHandler<ListContractCommentsQuery, IReadOnlyList<ContractCommentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractCommentDto>> Handle(ListContractCommentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractCommentDto>> HandleCoreAsync(ListContractCommentsQuery query, CancellationToken cancellationToken)
    {
        _ = await versions.GetByIdAsync(query.VersionId, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.VersionNotFound();
        var versionId = query.VersionId;
        var rows = await comments.ListAsync(c => c.DocumentVersionId == versionId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id).Select(ContractAuthoringPresenter.PresentComment)];
    }
}
