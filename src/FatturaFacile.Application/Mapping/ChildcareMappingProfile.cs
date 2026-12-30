// <copyright file="ChildcareMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Sales;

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
        _ = CreateMap<ChildcareDocumentRequirement, ChildcareDocumentRequirementDto>();
        _ = CreateMap<ChildcareChildDocument, ChildcareChildDocumentDto>()
            .ForCtorParam(nameof(ChildcareChildDocumentDto.SignedName), o => o.MapFrom(_ => (string?)null))
            .ForMember(d => d.SignedName, o => o.Ignore());
        _ = CreateMap<ChildcareSubsidyRule, ChildcareSubsidyRuleDto>()
            .ForCtorParam(nameof(ChildcareSubsidyRuleDto.Parameters), o => o.MapFrom((s, _) => Parameters(s.ParametersJson)))
            .ForMember(d => d.Parameters, o => o.Ignore());
        _ = CreateMap<ChildcareAttendance, ChildcareFamilyAttendanceDto>()
            .ForCtorParam(nameof(ChildcareFamilyAttendanceDto.CheckInAt), o => o.MapFrom((s, _) => ChildcareClock.TimeOfDay(s.CheckInAt)))
            .ForCtorParam(nameof(ChildcareFamilyAttendanceDto.CheckOutAt), o => o.MapFrom((s, _) => ChildcareClock.TimeOfDay(s.CheckOutAt)))
            .ForMember(d => d.CheckInAt, o => o.Ignore())
            .ForMember(d => d.CheckOutAt, o => o.Ignore());
        _ = CreateMap<ChildcareChildDocument, ChildcareFamilyDocumentDto>()
            .ForCtorParam(nameof(ChildcareFamilyDocumentDto.HasFile), o => o.MapFrom((s, _) => s.FilePath is not null))
            .ForMember(d => d.HasFile, o => o.Ignore());
        _ = CreateMap<Invoice, ChildcareFamilyInvoiceDto>()
            .ForCtorParam(nameof(ChildcareFamilyInvoiceDto.TotalGross), o => o.MapFrom((s, _) => s.TotalGross.ToString("0.00", CultureInfo.InvariantCulture)))
            .ForMember(d => d.TotalGross, o => o.Ignore());
    }

    private static string Time(TimeOnly value) => value.ToString(ChildcareClock.TimeFormat, CultureInfo.InvariantCulture);

    private static JsonElement Parameters(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static IReadOnlyDictionary<string, ChildcareWeeklyPlanDay> Days(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, ChildcareWeeklyPlanDay>>(json, JsonSerializerOptions.Web)
            ?? [with(StringComparer.Ordinal)];
}
