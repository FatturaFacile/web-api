// <copyright file="WithholdingRecipientRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Registers the services of the withholding recipients module.</summary>
public static class WithholdingRecipientRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddWithholdingRecipients(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RecipientRecords>();
        _ = services.AddScoped<RecipientViews>();
        _ = services.AddScoped<RecipientSettlementViews>();
        _ = services.AddScoped<CompensationEngine>();
        _ = services.AddScoped<InlCoverage>();
        _ = services.AddScoped<RecipientPaymentPoster>();
        _ = services.AddScoped<CuRecordViews>();
        _ = services.AddScoped<RecipientMonthFlow>();
        _ = services.AddScoped<InlPdfRenderer>();
        return services;
    }
}
