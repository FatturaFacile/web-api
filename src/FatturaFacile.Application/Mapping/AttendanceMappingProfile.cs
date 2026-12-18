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
        _ = CreateMap<AttTimesheet, AttTimesheetDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.WorkDate, o => o.MapFrom(s => AttendanceMappingHelpers.Day(s.WorkDate)))
            .ForMember(d => d.FirstClockInAt, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.FirstClockInAt)))
            .ForMember(d => d.LastClockOutAt, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.LastClockOutAt)))
            .ForMember(d => d.ComplianceAnomalies, o => o.MapFrom(s => AttendanceMappingHelpers.Anomalies(s)))
            .ForMember(d => d.ValidatedAt, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.ValidatedAt)))
            .ForMember(d => d.ClosedAt, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.ClosedAt)));
        _ = CreateMap<AttCorrection, AttCorrectionDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.Employee, o => o.Ignore())
            .ForMember(d => d.WorkDate, o => o.MapFrom(s => AttendanceMappingHelpers.Day(s.WorkDate)))
            .ForMember(d => d.RequestedTimestamp, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.RequestedTimestamp)))
            .ForMember(d => d.ReviewedAt, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.ReviewedAt)))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => AttendanceMappingHelpers.Instant(s.CreatedAt)));
        _ = CreateMap<AttTimeBankLedger, AttTimeBankLedgerDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.TeleworkPercentageYtd, o => o.MapFrom(s => (double)s.TeleworkPercentageYtd));
        _ = CreateMap<AttTimeBankTransaction, AttTimeBankTransactionDto>()
            .ForMember(d => d.DailyAttendanceTimesheetId, o => o.MapFrom(s => s.TimesheetId))
            .ForMember(d => d.EffectiveDate, o => o.MapFrom(s => AttendanceMappingHelpers.Day(s.EffectiveDate)));
        _ = CreateMap<AttClockDetail, AttClockDetailDto>()
            .ForMember(d => d.WorkDate, o => o.MapFrom(s => s.WorkDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
    }
}
