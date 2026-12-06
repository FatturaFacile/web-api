// <copyright file="CreateSupplierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Registers a supplier (Laravel "SupplierController::store" and "CreateSupplierAction").
/// </summary>
/// <param name="registrar">The supplier registrar.</param>
/// <param name="access">The supplier access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSupplierCommandHandler(SupplierRegistrar registrar, SupplierAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierCommand, SupplierDto>
{
    /// <inheritdoc />
    public Task<SupplierDto> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierDto> HandleCoreAsync(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await registrar.RegisterAsync(request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(supplier, cancellationToken).ConfigureAwait(false);
    }
}
