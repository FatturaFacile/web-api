// <copyright file="ExpenseMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the expense management entities.</summary>
public sealed class ExpenseMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ExpenseMappingProfile"/> class.</summary>
    public ExpenseMappingProfile()
    {
        _ = CreateMap<ExpenseAciVehicleRate, ExpenseAciRateDto>();
        _ = CreateMap<ExpenseCardAccount, ExpenseCardAccountDto>();
        _ = CreateMap<ExpenseLine, ExpenseClaimLineDto>()
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.PolicyViolations, o => o.MapFrom(s => ExpenseViolations.Parse(s.PolicyViolationsJson)))
            .ForMember(d => d.Mileage, o => o.Ignore())
            .ForMember(d => d.HasReceipt, o => o.MapFrom(s => s.ReceiptId != null));
        _ = CreateMap<ExpenseMileageClaim, ExpenseClaimMileageDto>()
            .ForMember(d => d.WaypointAddresses, o => o.MapFrom(s => ExpenseJson.Addresses(s.WaypointAddressesJson)));
        _ = CreateMap<ExpensePerDiem, ExpenseClaimPerDiemDto>()
            .ForMember(d => d.Warnings, o => o.MapFrom(s => ExpenseJson.Warnings(s.WarningsJson)));
        _ = CreateMap<ExpenseAuditLog, ExpenseClaimAuditDto>()
            .ForMember(d => d.Payload, o => o.MapFrom(s => ExpenseJson.Payload(s.PayloadJson)));
        _ = CreateMap<ExpensePayout, ExpenseClaimPayoutDto>();
    }
}
