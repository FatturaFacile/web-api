// <copyright file="DeleteSupplierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Deletes a supplier that is not locked (Laravel "SupplierController::destroy" with "SupplierPolicy::delete").
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSupplierCommandHandler(SupplierAccess access, IRepository<Supplier> suppliers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierCommand, bool>
{
    /// <inheritdoc />
    public Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        suppliers.Remove(supplier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
