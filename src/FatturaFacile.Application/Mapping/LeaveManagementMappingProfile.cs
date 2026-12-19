// <copyright file="LeaveManagementMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the leave management entities.</summary>
public sealed class LeaveManagementMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="LeaveManagementMappingProfile"/> class.</summary>
    public LeaveManagementMappingProfile()
    {
        _ = CreateMap<LmApprovalDelegation, LmDelegationDto>()
            .ForMember(d => d.IsActive, o => o.Ignore());
        _ = CreateMap<LmRequestApprovalStep, LmApprovalStepDto>();
        _ = CreateMap<LmEntitlementPolicy, LmPolicyDto>();
        _ = CreateMap<LmHolidayCalendar, LmHolidayCalendarDto>()
            .ForMember(d => d.Holidays, o => o.MapFrom(s => LmHolidayJson.Holidays(s.HolidaysJson)))
            .ForMember(d => d.WorkingDays, o => o.MapFrom(s => LmHolidayJson.WorkingDays(s.WorkingDaysJson)));
    }
}
