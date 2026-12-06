// <copyright file="GetSupplierContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Gets a supplier contract (Laravel "SupplierContractController::show").
/// </summary>
/// <param name="access">The contract access.</param>
public sealed class GetSupplierContractQueryHandler(SupplierContractAccess access) : IRequestHandler<GetSupplierContractQuery, SupplierContractDto>
{
    /// <inheritdoc />
    public Task<SupplierContractDto> Handle(GetSupplierContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierContractDto> HandleCoreAsync(GetSupplierContractQuery request, CancellationToken cancellationToken) =>
        SupplierContractPresenter.Map(await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
