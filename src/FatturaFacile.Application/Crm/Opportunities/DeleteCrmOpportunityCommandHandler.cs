// <copyright file="DeleteCrmOpportunityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="DeleteCrmOpportunityCommand"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmOpportunityCommandHandler(
    IRepository<CrmOpportunity> opportunities,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmOpportunityCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmOpportunityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmOpportunityCommand request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        opportunities.Remove(deal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
