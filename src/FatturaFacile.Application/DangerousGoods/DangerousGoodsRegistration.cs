// <copyright file="DangerousGoodsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Wms.CrossDocks;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Registers the services of the dangerous goods module.</summary>
public static class DangerousGoodsRegistration
{
    /// <summary>Adds the services; the ADR assessor replaces the null one of the WMS.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddDangerousGoods(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DangerousGoodsTexts>();
        _ = services.AddScoped<DangerousProducts>();
        _ = services.AddScoped<AdrLineAssembler>();
        _ = services.AddScoped<AdrEvaluator>();
        _ = services.AddScoped<DeliveryNoteAdrService>();
        _ = services.AddScoped<SdsAudienceResolver>();
        _ = services.AddScoped<SdsDispatcher>();
        _ = services.AddScoped<SdsDocumentDispatch>();
        _ = services.AddScoped<SdsLedger>();
        _ = services.AddScoped<IAdrLoadAssessor, AdrLoadAssessor>();
        _ = services.AddScoped<IDeliveryNoteDispatchGuard, DangerousGoodsDispatchGuard>();
        _ = services.AddScoped<IDeliveryNoteDispatchObserver, SdsDeliveryNoteDispatchObserver>();
        return services;
    }
}
