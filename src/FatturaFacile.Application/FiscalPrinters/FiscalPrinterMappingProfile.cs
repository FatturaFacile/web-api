// <copyright file="FiscalPrinterMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Maps the fiscal entities to their representations; JSON columns are filled by the presenter.</summary>
public sealed class FiscalPrinterMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="FiscalPrinterMappingProfile"/> class.</summary>
    public FiscalPrinterMappingProfile()
    {
        _ = CreateMap<FiscalPrinterDevice, FiscalDeviceDto>()
            .ForMember(d => d.VatDepartmentMapping, o => o.Ignore())
            .ForMember(d => d.PaymentTerminalConfig, o => o.Ignore())
            .ForMember(d => d.HasDriverConfig, o => o.MapFrom(s => s.DriverConfigProtected != null));
        _ = CreateMap<FiscalReceiptEmission, FiscalReceiptDto>()
            .ForMember(d => d.Device, o => o.Ignore())
            .ForMember(d => d.VatBreakdown, o => o.Ignore())
            .ForMember(d => d.Voided, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.RawRequestPayload, o => o.Ignore())
            .ForMember(d => d.RawDeviceResponse, o => o.Ignore());
        _ = CreateMap<DailyCorrispettiviClosure, FiscalClosureDto>()
            .ForMember(d => d.Device, o => o.Ignore())
            .ForMember(d => d.TotalVatBreakdown, o => o.Ignore());
        _ = CreateMap<PaymentTerminalTransaction, PaymentTerminalTransactionDto>()
            .ForMember(d => d.IsFinal, o => o.MapFrom(s => TerminalTransactionStatuses.IsFinal(s.Status)));
    }
}
