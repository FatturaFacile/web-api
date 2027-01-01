// <copyright file="DeleteCrmPartnerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="DeleteCrmPartnerCommand"/>.</summary>
/// <param name="partners">The partners.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmPartnerCommandHandler(IRepository<CrmPartner> partners, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmPartnerCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmPartnerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmPartnerCommand request, CancellationToken cancellationToken)
    {
        var partner = await partners.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPartner), request.Id);
        partners.Remove(partner);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
