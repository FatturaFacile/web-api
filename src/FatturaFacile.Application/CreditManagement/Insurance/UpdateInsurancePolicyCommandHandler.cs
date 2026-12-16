// <copyright file="UpdateInsurancePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>
/// Handles <see cref="UpdateInsurancePolicyCommand"/> (Laravel "InsuranceService::updatePolicy"): the dates are checked on the
/// merged policy, and a new total cover cannot be under the covers already granted.
/// </summary>
/// <param name="policies">The policies.</param>
/// <param name="ledger">The insurance figures.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class UpdateInsurancePolicyCommandHandler(IRepository<CreditInsurancePolicy> policies, CreditInsuranceLedger ledger, IUnitOfWork unitOfWork, InsurancePresenter presenter)
    : IRequestHandler<UpdateInsurancePolicyCommand, InsurancePolicyDto>
{
    /// <inheritdoc/>
    public Task<InsurancePolicyDto> Handle(UpdateInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsurancePolicyDto> HandleCoreAsync(UpdateInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsurancePolicyNotFound();
        InsurancePolicyRules.Apply(policy, request);
        InsurancePolicyRules.EnsureDates(policy);
        if (request.MaxTotalCover.Value is not null)
        {
            await ledger.EnsureTotalCoverAsync(policy, cancellationToken).ConfigureAwait(false);
        }

        policies.Update(policy);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PolicyAsync(policy, cancellationToken).ConfigureAwait(false);
    }
}
