// <copyright file="LeaveChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Copies the sent values on the leave configuration records.</summary>
public static class LeaveChanges
{
    /// <summary>Changes a leave type.</summary>
    /// <param name="type">The leave type.</param>
    /// <param name="fields">The sent values.</param>
    public static void Apply(LeaveType type, LeaveTypeFields fields)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(fields);
        type.Code = fields.Code.Or(fallback: null)?.Trim() ?? type.Code;
        type.Name = fields.Name.Or(fallback: null)?.Trim() ?? type.Name;
        type.Category = fields.Category.Or(fallback: null) ?? type.Category;
        type.IsPaid = fields.IsPaid.Or(fallback: null) ?? type.IsPaid;
        type.RequiresApproval = fields.RequiresApproval.Or(fallback: null) ?? type.RequiresApproval;
        type.RequiresAttachment = fields.RequiresAttachment.Or(fallback: null) ?? type.RequiresAttachment;
        type.AnnualEntitlementHours = fields.AnnualEntitlementHours.Or(fallback: null) ?? type.AnnualEntitlementHours;
        type.AccrualFrequency = fields.AccrualFrequency.Or(fallback: null) ?? type.AccrualFrequency;
        type.MaxCarryoverHours = fields.MaxCarryoverHours.Or(fallback: null) ?? type.MaxCarryoverHours;
        type.IsActive = fields.IsActive.Or(fallback: null) ?? type.IsActive;
    }

    /// <summary>Changes an accrual policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="fields">The sent values.</param>
    public static void Apply(LeaveAccrualPolicy policy, LeaveAccrualPolicyFields fields)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(fields);
        policy.LeaveTypeId = fields.LeaveTypeId.Or(fallback: null) ?? policy.LeaveTypeId;
        policy.Code = fields.Code.Or(fallback: null)?.Trim() ?? policy.Code;
        policy.Name = fields.Name.Or(fallback: null)?.Trim() ?? policy.Name;
        policy.EmploymentType = fields.EmploymentType.Or(policy.EmploymentType);
        policy.AnnualEntitlementHours = fields.AnnualEntitlementHours.Or(fallback: null) ?? policy.AnnualEntitlementHours;
        policy.AccrualFrequency = fields.AccrualFrequency.Or(fallback: null) ?? policy.AccrualFrequency;
        policy.ProrateByFte = fields.ProrateByFte.Or(fallback: null) ?? policy.ProrateByFte;
        policy.MaxBalanceHours = fields.MaxBalanceHours.Or(policy.MaxBalanceHours);
        policy.MaxCarryoverHours = fields.MaxCarryoverHours.Or(policy.MaxCarryoverHours);
        policy.ValidFrom = fields.ValidFrom.Or(fallback: null) ?? policy.ValidFrom;
        policy.ValidTo = fields.ValidTo.Or(policy.ValidTo);
        policy.IsActive = fields.IsActive.Or(fallback: null) ?? policy.IsActive;
        policy.SourceReference = fields.SourceReference.Or(policy.SourceReference);
    }
}
