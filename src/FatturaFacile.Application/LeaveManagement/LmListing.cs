// <copyright file="LmListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The grid columns of the leave management lists.</summary>
public static class LmListing
{
    /// <summary>Gets the approval chain columns.</summary>
    public static GridColumnMap<LmApprovalChain> Chains { get; } = new GridColumnMap<LmApprovalChain>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("leave_type", x => x.LeaveType)
        .Add("country", x => x.Country)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the delegation columns.</summary>
    public static GridColumnMap<LmApprovalDelegation> Delegations { get; } = new GridColumnMap<LmApprovalDelegation>()
        .Add("id", x => x.Id)
        .Add("delegator_user_id", x => x.DelegatorUserId)
        .Add("delegate_user_id", x => x.DelegateUserId)
        .Add("valid_from", x => x.ValidFrom)
        .Add("valid_to", x => x.ValidTo);

    /// <summary>Gets the holiday calendar columns.</summary>
    public static GridColumnMap<LmHolidayCalendar> HolidayCalendars { get; } = new GridColumnMap<LmHolidayCalendar>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("country", x => x.Country)
        .Add("canton_or_province_code", x => x.CantonOrProvinceCode)
        .Add("year", x => x.Year)
        .Add("is_active", x => x.IsActive);
}
