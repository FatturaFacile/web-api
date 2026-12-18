// <copyright file="HumanResourcesTimeReportsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.TimeClockDetails;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.Timesheets;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Mapping;

/// <summary>The mappings of the working time history, timesheets and meal bookings.</summary>
public sealed class HumanResourcesTimeReportsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="HumanResourcesTimeReportsMappingProfile"/> class.</summary>
    public HumanResourcesTimeReportsMappingProfile()
    {
        _ = CreateMap<TimeAuditRecord, TimeAuditEntryDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.Before, o => o.MapFrom(s => TimeReportJson.Parse(s.BeforeValues)))
            .ForMember(d => d.After, o => o.MapFrom(s => TimeReportJson.Parse(s.AfterValues)))
            .ForMember(d => d.OccurredAt, o => o.MapFrom(s => TimeClock.Format(s.OccurredAt)));
        _ = CreateMap<Timesheet, TimesheetDto>()
            .ForMember(d => d.EmployeeName, o => o.Ignore());
        _ = CreateMap<MealBooking, MealBookingDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.OccurredAt, o => o.MapFrom(s => TimeClock.Format(s.OccurredAt)));
    }
}
