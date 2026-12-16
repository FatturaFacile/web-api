// <copyright file="CreateInsuranceCoverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="CreateInsuranceCoverCommand"/> (Laravel "InsuranceService::createCover").</summary>
/// <param name="policies">The policies.</param>
/// <param name="covers">The covers.</param>
/// <param name="source">The customer reader.</param>
/// <param name="ledger">The insurance figures.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class CreateInsuranceCoverCommandHandler(
    IRepository<CreditInsurancePolicy> policies,
    IRepository<CreditInsuranceCover> covers,
    CustomerScoringSource source,
    CreditInsuranceLedger ledger,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    InsurancePresenter presenter) : IRequestHandler<CreateInsuranceCoverCommand, InsuranceCoverDto>
{
    /// <inheritdoc/>
    public Task<InsuranceCoverDto> Handle(CreateInsuranceCoverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsuranceCoverDto> HandleCoreAsync(CreateInsuranceCoverCommand request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.PolicyId, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsurancePolicyNotFound();
        var customerId = request.CustomerId.Value!.Value;
        await source.EnsureCustomerAsync(customerId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var cover = new CreditInsuranceCover { PolicyId = policy.Id, CustomerId = customerId };
        InsuranceCoverRules.Apply(cover, request);
        InsuranceCoverRules.Normalize(cover, policy, today);
        await ledger.EnsureCoverAllowedAsync(policy, cover, today, cancellationToken).ConfigureAwait(false);
        await covers.AddAsync(cover, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.CoverAsync(cover, cancellationToken).ConfigureAwait(false);
    }
}
