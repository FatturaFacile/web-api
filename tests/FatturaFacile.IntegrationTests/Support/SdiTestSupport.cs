// <copyright file="SdiTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and helpers of the SDI endpoint tests.
/// </summary>
public static class SdiTestSupport
{
    /// <summary>The envelopes.</summary>
    public const string EnvelopesRoot = "/api/v1/fpa-documents";

    /// <summary>The SDI operations.</summary>
    public const string SdiRoot = "/api/v1/sdi";

    /// <summary>The certified mailbox check.</summary>
    public const string PecTestPath = "/api/v1/italy/sdi-pec/test-connection";

    /// <summary>
    /// Seeds a tenant with the master data a FatturaPA file needs and the "manual" channel.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <param name="channel">The SDI channel of the tenant.</param>
    /// <returns>The world.</returns>
    public static Task<SdiWorld> SeedSdiWorldAsync(this ApiFactory factory, string label, string? channel = SdiChannels.Manual)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedSdiWorldCoreAsync(factory, label, channel);
    }

    /// <summary>
    /// Stores an outbound envelope with its file, as a transmission would.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="invoiceId">The invoice, if any.</param>
    /// <param name="status">The status.</param>
    /// <param name="xml">The stored file; none when <see langword="null"/>.</param>
    /// <returns>The identifier of the envelope.</returns>
    public static Task<Guid> AddEnvelopeAsync(this ApiFactory factory, Guid tenant, Guid? invoiceId = null, string status = FpaStatuses.Transmitted, string? xml = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddEnvelopeCoreAsync(factory, tenant, invoiceId, status, xml);
    }

    /// <summary>
    /// Turns the receipt simulator of a tenant on.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The identifier of the configuration.</returns>
    public static Task<Guid> EnableSimulatorAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var configuration = new SdiConfiguration();
            configuration.AssignTenant(tenant);
            configuration.EnableSandboxSimulator(true);
            ctx.Add(configuration);
            await ctx.SaveChangesAsync();
            return configuration.Id;
        });
    }

    private static async Task<SdiWorld> SeedSdiWorldCoreAsync(ApiFactory factory, string label, string? channel)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        // SDI refuses a Partita IVA with a wrong check digit, in the file of a self-invoice too
        var vat = WithCheckDigit(RandomNumberGenerator.GetInt32(1_000_000, 9_999_999).ToString(CultureInfo.InvariantCulture) + "000");
        var customer = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.SetFiscalIdentifiers(PurchasesTestSupport.TenantFiscalCode, "IT" + vat, null);
            tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                ["street"] = JsonSerializer.SerializeToElement("Via Roma 1"),
                ["postal_code"] = JsonSerializer.SerializeToElement("00100"),
                ["city"] = JsonSerializer.SerializeToElement("Roma"),
                ["province"] = JsonSerializer.SerializeToElement("RM"),
            });
            tenant.ChooseSdiChannel(channel);

            var contact = new Contact(ContactTypes.Customer, "IT");
            contact.SetLegalProfile(LegalTypes.Company, "Cliente " + label, null, null);
            contact.SetFiscalIdentifiers("IT12345678903", null, null, null);
            contact.SetInvoicing("ABC1234", null, null);
            contact.AssignTenant(world.Tenant);
            ctx.Contacts.Add(contact);
            var address = new ContactAddress(contact.Id, "Via Milano 2", "20100", "Milano", "IT");
            address.SetType(ContactAddressTypes.Billing);
            address.AssignTenant(world.Tenant);
            ctx.Add(address);
            await ctx.SaveChangesAsync();
            return contact.Id;
        });
        return new SdiWorld(world.Tenant, world.Foreign, world.OwnerEmail, world.DeniedEmail, world.ReaderEmail, customer);
    }

    private static string WithCheckDigit(string digits)
    {
        // Every second digit is doubled, and the figures of the double are added together
        var sum = digits.Select((digit, index) => index % 2 == 0 ? digit - '0' : SumOfFigures(2 * (digit - '0'))).Sum();
        return digits + ((10 - (sum % 10)) % 10).ToString(CultureInfo.InvariantCulture);
    }

    private static int SumOfFigures(int number) => number > 9 ? number - 9 : number;

    private static async Task<Guid> AddEnvelopeCoreAsync(ApiFactory factory, Guid tenant, Guid? invoiceId, string status, string? xml)
    {
        var path = $"sdi/{tenant}/seed/{Guid.NewGuid():N}.xml";
        if (xml is not null)
        {
            await using var scope = factory.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<ISdiFileStore>().SaveAsync(path, xml, CancellationToken.None);
        }

        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var document = new FpaDocument(FpaDirections.Outbound, "FPR12", "TD01");
            document.AssignTenant(tenant);
            document.LinkSources(invoiceId, null);
            document.Describe("FPR12", "TD01", "INV-SEED", new DateOnly(2026, 3, 1));
            document.NameFile("IT01234567890_00001.xml", "00001");
            if (xml is not null)
            {
                document.AttachXml(path, new string('a', 64));
            }

            document.Record(status, null);
            document.MarkTransmitted("SDI-" + Guid.NewGuid().ToString("N")[..12], DateTime.UtcNow);
            ctx.Add(document);
            await ctx.SaveChangesAsync();
            return document.Id;
        });
    }
}
