// <copyright file="ItalianVatPdfFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Prints;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host with a PDF renderer for the definitive prints.
/// </summary>
public sealed class ItalianVatPdfFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IItalianVatPrintRenderer>(new Renderer()));
    }

    private sealed class Renderer : IItalianVatPrintRenderer
    {
        public Task<byte[]> RenderAsync(ItalianVatPrintDocument document, CancellationToken cancellationToken) =>
            Task.FromResult("%PDF-test"u8.ToArray());
    }
}
