// <copyright file="ContactsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CrmApiExtensions.Contacts;

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Path, new
        {
            type = "customer",
            country = "ch",
            legal_type = "company",
            company_name = " Acme SA ",
            first_name = "Anna",
            last_name = "Bianchi",
            email = "info@acme.test",
            phone = "+41 91 000 00 00",
            vat_number = " che-116.281.710 mwst ",
            fiscal_code = "abc 123",
            uid_number = "CHE-116.281.710",
            eori_number = "ch123",
            sdi_code = "ABCDEFG",
            pec = "acme@pec.test",
            default_incoterm = "DAP",
            is_public_administration = true,
            is_healthcare_entity = "0",
            ebill_opt_in_preferred = false,
            document_language = "de",
            iban = "CH9300762011623852957",
            qr_iban = "CH4431999123000889012",
            registry_source = "SwissZefixUidBfs",
            rea_number_province = "MI-123",
            share_capital = 1000.5,
            legal_form = "SA_AG",
            vat_active_status = "Active",
            registry_last_verified_at = "2026-03-01",
            payment_terms_days = 45,
            hierarchy_type = "group",
            address = new { street = "Via Roma", house_number = "1", postal_code = "6900", city = "Lugano", state_canton = "TI", country = "ch" },
        });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        var shown = (await fetched.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.True(createdBody.GetProperty("success").GetBoolean());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal("customer", data.GetProperty("type").GetString());
        Assert.Equal("CH", data.GetProperty("country").GetString());
        Assert.Equal("Acme SA", data.GetProperty("company_name").GetString());
        Assert.Equal("CHE116281710MWST", data.GetProperty("vat_number").GetString());
        Assert.Equal("ABC123", data.GetProperty("fiscal_code").GetString());
        Assert.Equal("CHE116281710", data.GetProperty("uid_number").GetString());
        Assert.Equal("CH123", data.GetProperty("eori_number").GetString());
        Assert.True(data.GetProperty("is_public_administration").GetBoolean());
        Assert.False(data.GetProperty("is_healthcare_entity").GetBoolean());
        Assert.False(data.GetProperty("ebill_opt_in_preferred").GetBoolean());
        Assert.Equal("unknown", data.GetProperty("ebill_status").GetString());
        Assert.Equal("1000.50", data.GetProperty("share_capital").GetString());
        Assert.Equal(45, data.GetProperty("payment_terms_days").GetInt32());
        Assert.Equal("de", data.GetProperty("document_language").GetString());
        Assert.StartsWith("2026-03-01", data.GetProperty("registry_last_verified_at").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fiscal_verified_at").ValueKind);
        var address = Assert.Single(data.GetProperty("addresses").EnumerateArray());
        Assert.Equal("billing", address.GetProperty("type").GetString());
        Assert.True(address.GetProperty("is_default").GetBoolean());
        Assert.Equal("CH", address.GetProperty("country").GetString());
        Assert.Equal("TI", address.GetProperty("state_canton").GetString());
        Assert.Equal(0, data.GetProperty("persons").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal(1, shown.GetProperty("addresses").GetArrayLength());
    }

    [Fact]
    public async Task Create_WithOnlyTheRequiredFields_UsesTheDefaults()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var contact = await client.CreateContactAsync(new { type = "lead", country = "IT" });

        Assert.Equal(30, contact.GetProperty("payment_terms_days").GetInt32());
        Assert.True(contact.GetProperty("ebill_opt_in_preferred").GetBoolean());
        Assert.False(contact.GetProperty("is_public_administration").GetBoolean());
        Assert.Equal(JsonValueKind.Null, contact.GetProperty("company_name").ValueKind);
        Assert.Equal(0, contact.GetProperty("addresses").GetArrayLength());
    }

    [Fact]
    public async Task Create_WithAnEmptyAddressObject_IgnoresIt()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var contact = await client.CreateContactAsync(new { type = "customer", country = "CH", address = new { }, payment_terms_days = (int?)null });

        Assert.Equal(0, contact.GetProperty("addresses").GetArrayLength());
        Assert.Equal(30, contact.GetProperty("payment_terms_days").GetInt32());
    }

    [Fact]
    public async Task Update_AppliesOnlyTheSuppliedFields_WithPutAndPatch()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await client.CreateContactAsync(new
        {
            type = "customer",
            country = "CH",
            company_name = "Before",
            email = "before@x.test",
            iban = "CH9300762011623852957",
            vat_number = "CHE116281710",
            address = new { street = "Via Roma", postal_code = "6900", city = "Lugano", country = "CH" },
        });
        var id = contact.Id();

        using var patched = await client.PatchAsJsonAsync($"{Path}/{id}", new { company_name = "After", email = (string?)null, type = "supplier", country = "it" });
        using var put = await client.PutAsJsonAsync($"{Path}/{id}", new
        {
            phone = "123",
            iban = (string?)null,
            vat_number = "IT 00743110157",
            is_public_administration = true,
            is_healthcare_entity = true,
            ebill_opt_in_preferred = (bool?)null,
            registry_source = "EuViesVat",
            share_capital = 5,
            document_language = "fr",
            address = new { street = "Corso Italia", house_number = "9", postal_code = "20100", city = "Milano", state_canton = "MI", country = "it" },
        });
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        var patchedData = (await patched.ReadJsonAsync()).GetProperty("data");
        var putData = (await put.ReadJsonAsync()).GetProperty("data");
        var finalData = (await fetched.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        Assert.Equal("After", patchedData.GetProperty("company_name").GetString());
        Assert.Equal(JsonValueKind.Null, patchedData.GetProperty("email").ValueKind);
        Assert.Equal("supplier", patchedData.GetProperty("type").GetString());
        Assert.Equal("IT", patchedData.GetProperty("country").GetString());
        Assert.Equal("CH9300762011623852957", patchedData.GetProperty("iban").GetString());
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("123", putData.GetProperty("phone").GetString());
        Assert.Equal(JsonValueKind.Null, putData.GetProperty("iban").ValueKind);
        Assert.Equal("IT00743110157", putData.GetProperty("vat_number").GetString());
        Assert.True(putData.GetProperty("is_public_administration").GetBoolean());
        Assert.True(putData.GetProperty("is_healthcare_entity").GetBoolean());
        Assert.True(putData.GetProperty("ebill_opt_in_preferred").GetBoolean());
        Assert.Equal("After", putData.GetProperty("company_name").GetString());
        var addresses = finalData.GetProperty("addresses");
        Assert.Equal(1, addresses.GetArrayLength());
        Assert.Equal("Corso Italia", addresses[0].GetProperty("street").GetString());
        Assert.Equal("IT", addresses[0].GetProperty("country").GetString());
    }

    [Fact]
    public async Task Update_AttachesAParentAndTheHierarchyRulesApply()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var priceList = await client.CreateAsync("/api/v1/catalog/price-lists", new { name = "Retail " + Guid.NewGuid().ToString("N"), currency = "CHF" });
        var parent = await client.CreateContactAsync(new { type = "customer", country = "CH", company_name = "Parent" });
        var child = await client.CreateContactAsync(new { type = "customer", country = "CH", company_name = "Child", parent_id = parent.Id(), hierarchy_type = "subsidiary", price_list_id = priceList.Id() });

        using var loop = await client.PatchAsJsonAsync($"{Path}/{parent.Id()}", new { parent_id = child.Id() });
        using var self = await client.PatchAsJsonAsync($"{Path}/{parent.Id()}", new { parent_id = parent.Id() });
        using var cleared = await client.PatchAsJsonAsync($"{Path}/{child.Id()}", new { parent_id = (Guid?)null, price_list_id = (Guid?)null });
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(parent.Id(), child.GetProperty("parent_id").GetString());
        Assert.Equal("subsidiary", child.GetProperty("hierarchy_type").GetString());
        Assert.Equal(priceList.Id(), child.GetProperty("price_list_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, loop.StatusCode);
        Assert.True((await loop.ReadJsonAsync()).HasError("parent_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("parent_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("price_list_id").ValueKind);
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var rules = await client.PostAsJsonAsync(Path, new
        {
            type = "alien",
            country = "CHE",
            legal_type = "robot",
            email = "nope",
            phone = new string('1', 51),
            document_language = "xx",
            iban = new string('I', 35),
            qr_iban = new string('Q', 35),
            registry_source = "Nowhere",
            rea_number_province = new string('r', 41),
            share_capital = -1,
            legal_form = "Club",
            vat_active_status = "Maybe",
            payment_terms_days = -5,
            vat_number = new string('9', 31),
            sdi_code = "TOOLONGCODE",
            pec = "nope",
            default_incoterm = "WAYTOOLONGINCOTERM",
            hierarchy_type = new string('h', 51),
            first_name = new string('f', 101),
            price_list_id = Guid.CreateVersion7(),
            payment_term_id = Guid.CreateVersion7(),
            parent_id = Guid.CreateVersion7(),
        });
        using var company = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", legal_type = "company", company_name = new string('c', 256) });
        using var companyMissing = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", legal_type = "company" });
        using var personMissing = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", legal_type = "person", last_name = (string?)null });
        using var address = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", address = new { house_number = "1" } });
        using var addressRules = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", address = new { street = new string('s', 256), postal_code = new string('9', 21), city = new string('c', 256), country = "CHE" } });
        using var nullType = await client.PatchAsJsonAsync($"{Path}/{Guid.CreateVersion7()}", new { type = (string?)null, country = "x" });

        var missingBody = await missing.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True(missingBody.HasError("type"));
        Assert.True(missingBody.HasError("country"));
        var ruleBody = await rules.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        foreach (var field in new[]
        {
            "type", "country", "legal_type", "email", "phone", "document_language", "iban", "qr_iban", "registry_source",
            "rea_number_province", "share_capital", "legal_form", "vat_active_status", "payment_terms_days", "vat_number",
            "sdi_code", "pec", "default_incoterm", "hierarchy_type", "first_name", "price_list_id", "payment_term_id", "parent_id",
        })
        {
            Assert.True(ruleBody.HasError(field), field);
        }

        Assert.True((await company.ReadJsonAsync()).HasError("company_name"));
        Assert.True((await companyMissing.ReadJsonAsync()).HasError("company_name"));
        Assert.True((await personMissing.ReadJsonAsync()).HasError("last_name"));
        var addressBody = await address.ReadJsonAsync();
        foreach (var field in new[] { "address.street", "address.postal_code", "address.city", "address.country" })
        {
            Assert.True(addressBody.HasError(field), field);
        }

        var addressRuleBody = await addressRules.ReadJsonAsync();
        foreach (var field in new[] { "address.street", "address.postal_code", "address.city", "address.country" })
        {
            Assert.True(addressRuleBody.HasError(field), field);
        }

        var nullTypeBody = await nullType.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullType.StatusCode);
        Assert.True(nullTypeBody.HasError("type"));
        Assert.True(nullTypeBody.HasError("country"));
    }

    [Fact]
    public async Task WrongJsonTypes_AreReportedTogetherWithTheRuleErrors()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string body = /*lang=json,strict*/ """{ "type": 5, "country": "CH", "is_public_administration": "maybe", "share_capital": "x", "registry_last_verified_at": "yesterday", "payment_terms_days": "abc", "price_list_id": "nope", "address": { "street": 5 }, "email": 7 }""";

        using var response = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent(body, Encoding.UTF8, "application/json"));
        using var notAnObject = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", address = "x" });
        using var malformed = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent("{ nope", Encoding.UTF8, "application/json"));
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "type", "is_public_administration", "share_capital", "registry_last_verified_at", "payment_terms_days", "price_list_id", "address.street", "email" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnObject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task AddressUpdateWithoutRequiredParts_IsRejected()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await client.CreateContactAsync(new { type = "customer", country = "CH" });

        using var response = await client.PutAsJsonAsync($"{Path}/{contact.Id()}", new { address = new { street = "Only street" } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("address.city"));
    }

    [Fact]
    public async Task UnknownAndForeignContacts_AreNotFound()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var id in new[] { Guid.CreateVersion7(), foreign })
        {
            using var show = await client.GetAtAsync($"{Path}/{id}");
            using var put = await client.PutAsJsonAsync($"{Path}/{id}", new { phone = "1" });
            using var patch = await client.PatchAsJsonAsync($"{Path}/{id}", new { phone = "1" });
            using var delete = await client.DeleteAtAsync($"{Path}/{id}");

            Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, patch.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        }

        await factory.InGlobalScopeAsync(async ctx =>
        {
            Assert.False((await ctx.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == foreign)).IsDeleted);
            return 0;
        });
    }

    [Fact]
    public async Task ParentAndForeignReferences_AreRejected()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Path, new { type = "customer", country = "CH", parent_id = foreign });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("parent_id"));
    }

    [Fact]
    public async Task Destroy_RemovesTheChildrenRowsAndDetachesTheChildContacts()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = await client.CreateContactAsync(new { type = "customer", country = "CH", company_name = "Parent" });
        var parentId = Guid.Parse(parent.Id());
        var child = await client.CreateContactAsync(new { type = "customer", country = "CH", company_name = "Child", parent_id = parent.Id(), hierarchy_type = "subsidiary" });
        _ = await client.CreateAddressAsync(parentId);
        _ = await client.CreatePersonAsync(parentId, "Rossi");

        using var deleted = await client.DeleteAtAsync($"{Path}/{parentId}");
        var deletedBody = await deleted.ReadJsonAsync();
        using var gone = await client.GetAtAsync($"{Path}/{parentId}");
        using var detached = await client.GetAtAsync($"{Path}/{child.Id()}");
        using var addressesOfGone = await client.GetAtAsync($"{Path}/{parentId}/addresses");
        var childData = (await detached.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, deletedBody.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, addressesOfGone.StatusCode);
        Assert.Equal(JsonValueKind.Null, childData.GetProperty("parent_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, childData.GetProperty("hierarchy_type").ValueKind);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            Assert.True((await ctx.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == parentId)).IsDeleted);
            Assert.All(await ctx.ContactAddresses.IgnoreQueryFilters().Where(a => a.ContactId == parentId).ToListAsync(), a => Assert.True(a.IsDeleted));
            Assert.All(await ctx.ContactPersons.IgnoreQueryFilters().Where(p => p.ContactId == parentId).ToListAsync(), p => Assert.True(p.IsDeleted));
            return 0;
        });
    }

    [Fact]
    public async Task Contacts_AreIsolatedPerTenant()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        var other = await factory.SeedCrmWorldAsync("Contacts");
        _ = await factory.AddContactAsync(world.Tenant, "Mine", configure: c => c.SetFiscalIdentifiers("CHE116281710", null, null, null));
        _ = await factory.AddContactAsync(other.Tenant, "Theirs");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Path);

        Assert.Equal(["Mine"], (await list.ReadJsonAsync()).Names());
    }

    [Fact]
    public async Task GeneratedContactType_IsStoredWithTheTenantOfTheCaller()
    {
        var world = await factory.SeedCrmWorldAsync("Contacts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateContactAsync(new { type = "both", country = "DE", company_name = "Both" });

        await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == Guid.Parse(created.Id()));
            Assert.Equal(world.Tenant, row.TenantId);
            Assert.Equal(ContactTypes.Both, row.Type);
            Assert.Equal(world.Owner, row.CreatedBy);
            return 0;
        });
    }
}
