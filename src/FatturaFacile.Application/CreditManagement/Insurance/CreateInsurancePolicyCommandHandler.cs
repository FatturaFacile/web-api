// <copyright file="CreateInsurancePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="CreateInsurancePolicyCommand"/> (Laravel "InsuranceService::createPolicy").</summary>
/// <param name="policies">The policies.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class CreateInsurancePolicyCommandHandler(IRepository<CreditInsurancePolicy> policies, IUnitOfWork unitOfWork, InsurancePresenter presenter)
    : IRequestHandler<CreateInsurancePolicyCommand, InsurancePolicyDto>
{
    /// <inheritdoc/>
    public Task<InsurancePolicyDto> Handle(CreateInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsurancePolicyDto> HandleCoreAsync(CreateInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = new CreditInsurancePolicy();
        InsurancePolicyRules.Apply(policy, request);
        InsurancePolicyRules.EnsureDates(policy);
        await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PolicyAsync(policy, cancellationToken).ConfigureAwait(false);
    }
}
