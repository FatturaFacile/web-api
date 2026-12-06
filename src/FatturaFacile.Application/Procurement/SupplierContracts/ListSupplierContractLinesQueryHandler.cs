// <copyright file="ListSupplierContractLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Lists the items of a framework agreement (Laravel "FrameworkAgreementController::lines"); the list is not paged.
/// </summary>
/// <param name="access">The contract access.</param>
/// <param name="lines">The agreement lines.</param>
public sealed class ListSupplierContractLinesQueryHandler(SupplierContractAccess access, IRepository<SupplierContractLine> lines)
    : IRequestHandler<ListSupplierContractLinesQuery, IReadOnlyList<SupplierContractLineDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SupplierContractLineDto>> Handle(ListSupplierContractLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierContractLineDto>> HandleCoreAsync(ListSupplierContractLinesQuery request, CancellationToken cancellationToken)
    {
        var contract = await access.RequireAsync(request.ContractId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.SupplierContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.PriceValidFrom).ThenBy(l => l.CreatedAt).Select(SupplierContractLinePresenter.Map)];
    }
}
