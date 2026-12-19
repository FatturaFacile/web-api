// <copyright file="PrintDesignerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Registers the services of the print designer module.</summary>
public static class PrintDesignerRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddPrintDesigner(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PrintDesignerTexts>();
        _ = services.AddScoped<PrintTemplateValidation>();
        _ = services.AddScoped<PrintTemplateWriter>();
        _ = services.AddScoped<PrintTemplateLoader>();
        _ = services.AddScoped<PrintTemplatePresenter>();
        _ = services.AddScoped<PrintBindingFieldTree>();
        _ = services.AddScoped<PrintDocumentLookupService>();
        _ = services.AddScoped<IPrintDocumentLookup, InvoicePrintDocumentLookup>();
        _ = services.AddScoped<IPrintDocumentLookup, DeliveryNotePrintDocumentLookup>();
        return services;
    }
}
