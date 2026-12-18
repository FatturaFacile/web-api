// <copyright file="LeaveAccrualPolicyWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Applies the values of an accrual policy, checks them against the stored records and saves.</summary>
/// <param name="policies">The policies.</param>
/// <param name="types">The leave types.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LeaveAccrualPolicyWriter(IRepository<LeaveAccrualPolicy> policies, IRepository<LeaveType> types, IUnitOfWork unitOfWork, IMapper mapper)
{
    /// <summary>Stores a new or changed policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="creating">Whether the policy is new.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored policy.</returns>
    public Task<LeaveAccrualPolicyDto> SaveAsync(LeaveAccrualPolicy policy, LeaveAccrualPolicyFields fields, bool creating, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(fields);
        return SaveCoreAsync(policy, fields, creating, cancellationToken);
    }

    private async Task<LeaveAccrualPolicyDto> SaveCoreAsync(LeaveAccrualPolicy policy, LeaveAccrualPolicyFields fields, bool creating, CancellationToken cancellationToken)
    {
        LeaveChanges.Apply(policy, fields);
        var typeId = policy.LeaveTypeId;
        if (!await types.AnyAsync(x => x.Id == typeId, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.LeaveTypeUnknown();
        }

        if (policy.ValidTo < policy.ValidFrom)
        {
            throw HrErrors.LeavePolicyPeriod();
        }

        var (id, code) = (policy.Id, policy.Code);
        if (await policies.AnyAsync(x => x.Code == code && x.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.LeavePolicyCodeExists();
        }

        if (creating)
        {
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LeaveAccrualPolicyDto>(policy);
    }
}
