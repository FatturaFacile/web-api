// <copyright file="GetInsurancePolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="GetInsurancePolicyQuery"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class GetInsurancePolicyQueryHandler(IRepository<CreditInsurancePolicy> policies, InsurancePresenter presenter)
    : IRequestHandler<GetInsurancePolicyQuery, InsurancePolicyDto>
{
    /// <inheritdoc/>
    public Task<InsurancePolicyDto> Handle(GetInsurancePolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsurancePolicyDto> HandleCoreAsync(GetInsurancePolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsurancePolicyNotFound();
        return await presenter.PolicyAsync(policy, cancellationToken).ConfigureAwait(false);
    }
}
