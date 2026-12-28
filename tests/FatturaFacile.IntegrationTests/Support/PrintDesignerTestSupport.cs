// <copyright file="PrintDesignerTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

public static class PrintDesignerTestSupport
{
    public const string Root = "/api/v1/print-templates";

    public const string Letterheads = Root + "/letterhead-profiles";

    public const string ValidLayout = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Document.Number}}\"}]}";

    public static Task<CatalogWorld> SeedPrintWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:print_designer");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new CatalogWorld(tenant.Id, foreign.Id, owner.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    public static object TemplateBody(string name, string documentType = "invoice", string layout = ValidLayout, params (string Key, object? Value)[] extra)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = name,
            ["document_type"] = documentType,
            ["page_size"] = "a4",
            ["layout_schema_json"] = System.Text.Json.JsonElement.Parse(layout),
        };
        foreach (var (key, value) in extra)
        {
            body[key] = value;
        }

        return body;
    }

    public static Task<Guid> SeedSystemTemplateAsync(this ApiFactory factory, string documentType = "invoice")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var template = new PrintDocumentTemplate
            {
                Name = "System " + Guid.NewGuid().ToString("N")[..6],
                DocumentType = documentType,
                IsSystem = true,
                SystemKey = "sys_" + Guid.NewGuid().ToString("N")[..8],
                LayoutSchemaJson = ValidLayout,
            };
            _ = ctx.Add(template);
            _ = await ctx.SaveChangesAsync();
            return template.Id;
        });
    }

    public static Task SeedDocumentsAsync(this ApiFactory factory, Guid tenant, string invoiceNumber, string noteNumber)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(null, "Cantina Print", null, null);
            contact.AssignTenant(tenant);
            _ = ctx.Add(contact);
            var invoice = new Invoice(contact.Id, invoiceNumber, InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            invoice.AssignTenant(tenant);
            _ = ctx.Invoices.Add(invoice);
            var note = new DeliveryNote(contact.Id, noteNumber, new DateOnly(2026, 3, 2));
            note.AssignTenant(tenant);
            _ = ctx.Add(note);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }
}
