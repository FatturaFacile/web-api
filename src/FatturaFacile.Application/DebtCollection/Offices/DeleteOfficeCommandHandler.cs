// <copyright file="DeleteOfficeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Handles <see cref="DeleteOfficeCommand"/>.</summary>
/// <param name="offices">The offices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOfficeCommandHandler(IRepository<EnforcementOffice> offices, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOfficeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOfficeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOfficeCommand request, CancellationToken cancellationToken)
    {
        var office = await offices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.OfficeNotFound();
        offices.Remove(office);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
