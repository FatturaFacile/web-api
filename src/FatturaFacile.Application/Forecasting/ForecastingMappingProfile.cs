// <copyright file="ForecastingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Domain.Forecasting;

namespace FatturaFacile.Application.Forecasting;

/// <summary>The maps of the forecasting module.</summary>
public sealed class ForecastingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ForecastingMappingProfile"/> class.</summary>
    public ForecastingMappingProfile()
    {
        _ = CreateMap<SkuDemandForecast, SkuDemandForecastDto>()
            .ForMember(d => d.ForecastPeriodStart, o => o.MapFrom(s => s.ForecastPeriodStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
            .ForMember(d => d.ForecastPeriodEnd, o => o.MapFrom(s => s.ForecastPeriodEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        _ = CreateMap<CustomerPaymentModel, PaymentBehaviorDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.OpenInvoices, o => o.Ignore());
    }
}
