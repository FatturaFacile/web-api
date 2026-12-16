// <copyright file="DeleteInsurancePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="DeleteInsurancePolicyCommand"/> (Laravel "InsuranceService::deletePolicy").</summary>
/// <param name="policies">The policies.</param>
/// <param name="covers">The covers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInsurancePolicyCommandHandler(IRepository<CreditInsurancePolicy> policies, IRepository<CreditInsuranceCover> covers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInsurancePolicyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsurancePolicyNotFound();
        if (await covers.AnyAsync(c => c.PolicyId == policy.Id, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.InsurancePolicyHasCovers();
        }

        policies.Remove(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
