// <copyright file="SavePolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="SavePolicyCommand"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePolicyCommandHandler(IRepository<LmEntitlementPolicy> policies, LmActors actors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SavePolicyCommand, LmPolicyDto>
{
    /// <inheritdoc/>
    public Task<LmPolicyDto> Handle(SavePolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(LmEntitlementPolicy policy, SavePolicyCommand request)
    {
        policy.Code = request.Code!.Trim();
        policy.Name = request.Name!.Trim();
        policy.Country = request.Country!;
        policy.LeaveType = request.LeaveType!;
        policy.CcnlOrContractRef = request.CcnlOrContractRef;
        policy.UnitMode = request.UnitMode!;
        policy.AnnualEntitlement = request.AnnualEntitlement!.Value;
        policy.AnnualEntitlementUnder20 = request.AnnualEntitlementUnder20;
        policy.AnnualEntitlementOver50 = request.AnnualEntitlementOver50;
        policy.AccrualFrequency = request.AccrualFrequency!;
        policy.MaxCarryOver = request.MaxCarryOver;
        policy.ExpirationMonths = request.ExpirationMonths;
        policy.InsurerIndemnityPercentTier2 = request.InsurerIndemnityPercentTier2;
        policy.ComportoMaxDays = request.ComportoMaxDays;
        policy.Legge104MonthlyDaysLimit = request.Legge104MonthlyDaysLimit;
        policy.MetadataJson = request.MetadataJson;
        policy.HoursPerWorkday = request.HoursPerWorkday ?? policy.HoursPerWorkday;
        policy.ProrateByFte = request.ProrateByFte ?? policy.ProrateByFte;
        policy.ProrateHireTermination = request.ProrateHireTermination ?? policy.ProrateHireTermination;
        policy.MinDaysWorkedInMonthForAccrual = request.MinDaysWorkedInMonthForAccrual ?? policy.MinDaysWorkedInMonthForAccrual;
        policy.Inps18MonthAlertEnabled = request.Inps18MonthAlertEnabled ?? policy.Inps18MonthAlertEnabled;
        policy.RequiresApproval = request.RequiresApproval ?? policy.RequiresApproval;
        policy.RequiresMedicalCertificate = request.RequiresMedicalCertificate ?? policy.RequiresMedicalCertificate;
        policy.RequiresInpsPuc = request.RequiresInpsPuc ?? policy.RequiresInpsPuc;
        policy.WaitingPeriodDays = request.WaitingPeriodDays ?? policy.WaitingPeriodDays;
        policy.EmployerIndemnityPercent = request.EmployerIndemnityPercent ?? policy.EmployerIndemnityPercent;
        policy.InsurerIndemnityPercent = request.InsurerIndemnityPercent ?? policy.InsurerIndemnityPercent;
        policy.ComportoWindowMonths = request.ComportoWindowMonths ?? policy.ComportoWindowMonths;
        policy.ChCurtailmentGraceMonths = request.ChCurtailmentGraceMonths ?? policy.ChCurtailmentGraceMonths;
        policy.ChCurtailmentEnabled = request.ChCurtailmentEnabled ?? policy.ChCurtailmentEnabled;
        policy.IsPaid = request.IsPaid ?? policy.IsPaid;
        policy.IsActive = request.IsActive ?? policy.IsActive;
    }

    private async Task<LmPolicyDto> HandleCoreAsync(SavePolicyCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var policy = request.Id is { } id
            ? await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.PolicyNotFound()
            : null;
        var code = request.Code!.Trim();
        var ownId = policy?.Id;
        if (await policies.AnyAsync(x => x.Code == code && x.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.PolicyExists();
        }

        var creating = policy is null;
        policy ??= new LmEntitlementPolicy();
        Apply(policy, request);
        if (creating)
        {
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LmPolicyDto>(policy);
    }
}
