// <copyright file="UpdateInsuranceCoverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="UpdateInsuranceCoverCommand"/> (Laravel "InsuranceService::updateCover").</summary>
/// <param name="policies">The policies.</param>
/// <param name="covers">The covers.</param>
/// <param name="ledger">The insurance figures.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class UpdateInsuranceCoverCommandHandler(
    IRepository<CreditInsurancePolicy> policies,
    IRepository<CreditInsuranceCover> covers,
    CreditInsuranceLedger ledger,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    InsurancePresenter presenter) : IRequestHandler<UpdateInsuranceCoverCommand, InsuranceCoverDto>
{
    /// <inheritdoc/>
    public Task<InsuranceCoverDto> Handle(UpdateInsuranceCoverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsuranceCoverDto> HandleCoreAsync(UpdateInsuranceCoverCommand request, CancellationToken cancellationToken)
    {
        var cover = await covers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsuranceCoverNotFound();
        var policy = await policies.GetByIdAsync(cover.PolicyId, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.InsurancePolicyNotFound();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        InsuranceCoverRules.Apply(cover, request);
        InsuranceCoverRules.Normalize(cover, policy, today);
        await ledger.EnsureCoverAllowedAsync(policy, cover, today, cancellationToken).ConfigureAwait(false);
        covers.Update(cover);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.CoverAsync(cover, cancellationToken).ConfigureAwait(false);
    }
}
