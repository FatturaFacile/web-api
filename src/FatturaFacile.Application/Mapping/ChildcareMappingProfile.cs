// <copyright file="ChildcareMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Domain.Childcare;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the childcare records without encrypted data; the others are presented by the module.</summary>
public sealed class ChildcareMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ChildcareMappingProfile"/> class.</summary>
    public ChildcareMappingProfile()
    {
        _ = CreateMap<ChildcareGroup, ChildcareGroupDto>()
            .ForCtorParam(nameof(ChildcareGroupDto.ActiveChildren), o => o.MapFrom(_ => (int?)null))
            .ForCtorParam(nameof(ChildcareGroupDto.PlacesLeft), o => o.MapFrom(_ => (int?)null))
            .ForMember(d => d.ActiveChildren, o => o.Ignore())
            .ForMember(d => d.PlacesLeft, o => o.Ignore());
        _ = CreateMap<ChildcareWeeklyPlan, ChildcareWeeklyPlanDto>()
            .ForCtorParam(nameof(ChildcareWeeklyPlanDto.Days), o => o.MapFrom((s, _) => Days(s.DaysJson)))
            .ForMember(d => d.Days, o => o.Ignore());
        _ = CreateMap<ChildcareFeePlan, ChildcareFeePlanDto>();
        _ = CreateMap<ChildcareChildFee, ChildcareChildFeeDto>();
        _ = CreateMap<ChildcareStaffShift, ChildcareStaffShiftDto>()
            .ForCtorParam(nameof(ChildcareStaffShiftDto.StartsAt), o => o.MapFrom((s, _) => Time(s.StartsAt)))
            .ForCtorParam(nameof(ChildcareStaffShiftDto.EndsAt), o => o.MapFrom((s, _) => Time(s.EndsAt)))
            .ForMember(d => d.StartsAt, o => o.Ignore())
            .ForMember(d => d.EndsAt, o => o.Ignore());
        _ = CreateMap<ChildcareActivity, ChildcareActivityDto>()
            .ForCtorParam(nameof(ChildcareActivityDto.StartsAt), o => o.MapFrom((s, _) => Time(s.StartsAt)))
            .ForCtorParam(nameof(ChildcareActivityDto.EndsAt), o => o.MapFrom((s, _) => Time(s.EndsAt)))
            .ForCtorParam(nameof(ChildcareActivityDto.Enrolments), o => o.MapFrom(_ => (IReadOnlyList<ChildcareActivityEnrolmentDto>?)null))
            .ForMember(d => d.StartsAt, o => o.Ignore())
            .ForMember(d => d.EndsAt, o => o.Ignore())
            .ForMember(d => d.Enrolments, o => o.Ignore());
        _ = CreateMap<ChildcareActivityEnrolment, ChildcareActivityEnrolmentDto>();
    }

    private static string Time(TimeOnly value) => value.ToString(ChildcareClock.TimeFormat, CultureInfo.InvariantCulture);

    private static IReadOnlyDictionary<string, ChildcareWeeklyPlanDay> Days(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, ChildcareWeeklyPlanDay>>(json, JsonSerializerOptions.Web)
            ?? [with(StringComparer.Ordinal)];
}
