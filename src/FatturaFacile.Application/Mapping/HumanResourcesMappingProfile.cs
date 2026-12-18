// <copyright file="HumanResourcesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.HumanResources.ChangeRequests;
using FatturaFacile.Application.HumanResources.Contracts;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.HumanResources.Deliveries;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.HumanResources.Lifecycle;
using FatturaFacile.Application.HumanResources.MasterData;
using FatturaFacile.Application.HumanResources.Organization;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Mapping;

/// <summary>The human resources mappings.</summary>
public sealed class HumanResourcesMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="HumanResourcesMappingProfile"/> class.</summary>
    public HumanResourcesMappingProfile()
    {
        _ = CreateMap<Employee, EmployeeDto>()
            .ForMember(d => d.StatusPeriod, o => o.MapFrom(s => new EmployeeStatusPeriodDto(s.StatusStartedOn, s.StatusEndsOn, s.StatusReason, s.StatusPrevious)));
        _ = CreateMap<EmployeeLifecycleEvent, EmployeeLifecycleEventDto>();
        _ = CreateMap<ContractSalaryComponent, SalaryComponentDto>();
        _ = CreateMap<EmploymentContract, EmploymentContractDto>()
            .ForMember(d => d.Terms, o => o.MapFrom(s => Parse(s.Terms)))
            .ForMember(d => d.SalaryComponents, o => o.Ignore());
        _ = CreateMap<Department, DepartmentDto>();
        _ = CreateMap<LeaveType, LeaveTypeDto>();
        _ = CreateMap<LeaveAccrualPolicy, LeaveAccrualPolicyDto>();
        _ = CreateMap<LeaveBalance, LeaveBalanceDto>()
            .ForMember(d => d.EmployeeName, o => o.Ignore());
        _ = CreateMap<LeaveRequest, LeaveRequestDto>()
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.LeaveTypeName, o => o.Ignore())
            .ForMember(d => d.Reason, o => o.Ignore());
        _ = CreateMap<LeaveType, OwnLeaveTypeDto>();
        _ = CreateMap<ClockEvent, ClockEventDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.OccurredAt, o => o.MapFrom(s => TimeClock.Format(s.OccurredAt)))
            .ForMember(d => d.DeletedAt, o => o.MapFrom(s => s.VoidedAt == null ? null : TimeClock.FormatUtc(s.VoidedAt.Value)))
            .ForMember(d => d.DeletedBy, o => o.MapFrom(s => s.VoidedByUserId))
            .ForMember(d => d.DeletionReason, o => o.MapFrom(s => s.VoidReason))
            .ForMember(d => d.HasGps, o => o.MapFrom(s => s.GpsLat != null));
        _ = CreateMap<DailyTimeRecord, DailyTimeRecordDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.WorkDate, o => o.MapFrom(s => s.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
            .ForMember(d => d.StartTime, o => o.MapFrom(s => s.StartTime == null ? null : TimeClock.Format(s.StartTime.Value)))
            .ForMember(d => d.EndTime, o => o.MapFrom(s => s.EndTime == null ? null : TimeClock.Format(s.EndTime.Value)));
        _ = CreateMap<Position, PositionDto>();
        _ = CreateMap<EmergencyContact, EmergencyContactDto>()
            .ForMember(d => d.Phone, o => o.Ignore())
            .ForMember(d => d.AlternatePhone, o => o.Ignore());
        _ = CreateMap<ResidencePermit, ResidencePermitDto>()
            .ForMember(d => d.PermitNumber, o => o.Ignore())
            .ForMember(d => d.IsExpired, o => o.Ignore());
        _ = CreateMap<EmployeeDocument, EmployeeDocumentDto>();
        _ = CreateMap<Employee, EmployeeDossierDto>()
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.EmployeeNumber))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.EmploymentStatus))
            .ForMember(d => d.SwissAhvNumber, o => o.Ignore())
            .ForMember(d => d.ItalianCodiceFiscale, o => o.Ignore())
            .ForMember(d => d.Iban, o => o.Ignore())
            .ForMember(d => d.MedicalFitnessNotes, o => o.Ignore())
            .ForMember(d => d.DisciplinaryNotes, o => o.Ignore())
            .ForMember(d => d.AccessLevel, o => o.Ignore())
            .ForMember(d => d.ActiveContract, o => o.Ignore())
            .ForMember(d => d.PermitProfile, o => o.Ignore());
        _ = CreateMap<EmploymentContract, DossierContractDto>()
            .ForMember(d => d.ItCcnlName, o => o.MapFrom(s => s.CollectiveAgreement))
            .ForMember(d => d.ItCcnlLevel, o => o.MapFrom(s => s.LevelCode));
        _ = CreateMap<WorkPermitProfile, DossierPermitDto>()
            .ForMember(d => d.TeleworkPercentageYtd, o => o.Ignore())
            .ForMember(d => d.TeleworkAlertLevel, o => o.Ignore());
        _ = CreateMap<WorkPermitProfile, PermitProfileDto>()
            .ForMember(d => d.PermitNumber, o => o.Ignore())
            .ForMember(d => d.TeleworkPercentageYtd, o => o.Ignore())
            .ForMember(d => d.TeleworkAlertLevel, o => o.Ignore());
        _ = CreateMap<DossierHistoryEntry, DossierHistoryDto>()
            .ForMember(d => d.PreviousSnapshot, o => o.Ignore())
            .ForMember(d => d.NewSnapshot, o => o.Ignore());
        _ = CreateMap<DocumentDelivery, DocumentDeliveryDto>();
        _ = CreateMap<DocumentAccessLog, DocumentAccessLogDto>();
        _ = CreateMap<PayslipSplitBatch, PayslipBatchDto>()
            .ForMember(d => d.UnmatchedPagesReport, o => o.Ignore())
            .ForMember(d => d.Deliveries, o => o.Ignore());
        _ = CreateMap<ProfileChangeRequest, ProfileChangeRequestDto>()
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.ProposedPayload, o => o.Ignore());
        _ = CreateMap<Employee, OwnProfileDto>();
        _ = CreateMap<RemoteWorkLog, RemoteWorkLogDto>();
        _ = CreateMap<BorderMunicipality, BorderMunicipalityDto>();
    }

    private static JsonElement? Parse(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
