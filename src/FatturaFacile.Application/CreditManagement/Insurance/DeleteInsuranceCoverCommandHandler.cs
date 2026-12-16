// <copyright file="DeleteInsuranceCoverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="DeleteInsuranceCoverCommand"/>.</summary>
/// <param name="covers">The covers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInsuranceCoverCommandHandler(IRepository<CreditInsuranceCover> covers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInsuranceCoverCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteInsuranceCoverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteInsuranceCoverCommand request, CancellationToken cancellationToken)
    {
        var cover = await covers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsuranceCoverNotFound();
        covers.Remove(cover);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
