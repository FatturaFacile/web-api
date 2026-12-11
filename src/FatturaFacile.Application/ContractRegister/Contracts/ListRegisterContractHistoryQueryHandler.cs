// <copyright file="ListRegisterContractHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="ListRegisterContractHistoryQuery"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="changes">The status history.</param>
public sealed class ListRegisterContractHistoryQueryHandler(ContractRegisterBook book, IRepository<ContractStatusChange> changes)
    : IRequestHandler<ListRegisterContractHistoryQuery, IReadOnlyList<ContractStatusChangeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractStatusChangeDto>> Handle(ListRegisterContractHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractStatusChangeDto>> HandleCoreAsync(ListRegisterContractHistoryQuery query, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var rows = await changes.ListAsync(c => c.ContractKind == query.Kind && c.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id).Select(ContractRegisterPresenter.PresentChange)];
    }
}
