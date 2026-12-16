// <copyright file="DeleteLeaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="DeleteLeaseCommand"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLeaseCommandHandler(IRepository<LeaseContract> contracts, IUnitOfWork unitOfWork) : IRequestHandler<DeleteLeaseCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteLeaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteLeaseCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        if (!string.Equals(contract.Status, LeaseCatalog.Draft, StringComparison.Ordinal))
        {
            throw LeaseErrors.OnlyDraftDeletable(contract.Status);
        }

        contracts.Remove(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
