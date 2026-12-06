// <copyright file="DeleteSupplierTermCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Removes a cash-discount agreement (Laravel "SupplierTermService::delete").
/// </summary>
/// <param name="terms">The agreements.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSupplierTermCommandHandler(IRepository<PayableSupplierTerm> terms, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierTermCommand, bool>
{
    /// <inheritdoc />
    public Task<bool> Handle(DeleteSupplierTermCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteSupplierTermCommand request, CancellationToken cancellationToken)
    {
        var term = await terms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayableErrors.SupplierTermMissing();
        terms.Remove(term);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
