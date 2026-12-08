// <copyright file="ItalianVatPrintPdfTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatPrintPdfTests(ItalianVatPdfFactory factory) : IClassFixture<ItalianVatPdfFactory>
{
    [Fact]
    public async Task Pdf_IsDownloadedWithTheRegisterFileName()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpPdf");
        var section = await world.Client.SectionIdAsync("VEN");
        _ = await world.Client.RecordEntryAsync(section);
        var print = await world.Client.PrintAsync(section);

        using var response = await world.Client.GetAsync(new Uri($"{PrintsRoot}/{print.Id()}/pdf", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("registro-iva-ven-2025-1.pdf", response.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal("%PDF-test", await response.Content.ReadAsStringAsync());
    }
}
