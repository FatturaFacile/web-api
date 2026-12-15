// <copyright file="DeleteScorecardFactorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="DeleteScorecardFactorCommand"/>.</summary>
/// <param name="factors">The factors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteScorecardFactorCommandHandler(IRepository<CreditScorecardFactor> factors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteScorecardFactorCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteScorecardFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteScorecardFactorCommand request, CancellationToken cancellationToken)
    {
        var factor = await factors.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.FactorNotFound();
        factors.Remove(factor);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
