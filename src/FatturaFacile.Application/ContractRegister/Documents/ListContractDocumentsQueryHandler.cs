// <copyright file="ListContractDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Handles <see cref="ListContractDocumentsQuery"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="library">The document library.</param>
public sealed class ListContractDocumentsQueryHandler(ContractRegisterBook book, IContractDocumentLibrary library)
    : IRequestHandler<ListContractDocumentsQuery, IReadOnlyList<ContractDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractDocumentDto>> Handle(ListContractDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractDocumentDto>> HandleCoreAsync(ListContractDocumentsQuery query, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        return await library.ListAsync(query.Kind, contract.Id, cancellationToken).ConfigureAwait(false);
    }
}
