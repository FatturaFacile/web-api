// <copyright file="AttendanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the attendance entities.</summary>
public sealed class AttendanceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AttendanceMappingProfile"/> class.</summary>
    public AttendanceMappingProfile()
    {
        _ = CreateMap<AttGeofenceSite, AttSiteDto>()
            .ForMember(d => d.Latitude, o => o.MapFrom(s => (double)s.Latitude))
            .ForMember(d => d.Longitude, o => o.MapFrom(s => (double)s.Longitude))
            .ForMember(d => d.AllowedWifiSsids, o => o.MapFrom(s => AttendancePunches.SplitSsids(s.AllowedWifiSsids)))
            .ForMember(d => d.HasKioskToken, o => o.MapFrom(s => s.KioskTokenHash != null))
            .ForMember(d => d.KioskTokenIssuedAt, o => o.MapFrom(s => AttendanceMappingHelpers.SecretIssued(s)));
        _ = CreateMap<AttSetting, AttSettingDto>()
            .ForMember(d => d.IsDefault, o => o.Ignore());
        _ = CreateMap<AttClockDetail, AttClockDetailDto>()
            .ForMember(d => d.WorkDate, o => o.MapFrom(s => s.WorkDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
    }
}
