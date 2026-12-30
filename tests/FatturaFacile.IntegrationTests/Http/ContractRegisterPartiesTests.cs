// <copyright file="ContractRegisterPartiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The parties of a contract of the register: linking a contact, a supplier, a user or an external person, the names resolved on the
/// list, the duplicate roles, the removal, the validation, the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractRegisterPartiesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Register = "/api/v1/contract-register";

    [Fact]
    public async Task Create_LinksEveryTypeOfParty_AndTheListResolvesTheirNames()
    {
        var (world, supplier, contract) = await SeedAsync("PtCreate");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme Legal");
        var person = await factory.AddContactAsync(world.Tenant, "x", configure: c => c.SetLegalProfile(null, null, "Mario", "Rossi"));
        var unnamed = await factory.AddContactAsync(world.Tenant, "x", configure: c => c.SetLegalProfile(null, null, null, null));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Register}/supplier/{contract}/parties";

        using var asContact = await client.PostAsJsonAsync(url, new { party_type = "contact", party_id = contact, role = "signatory", email = "legal@example.com", notes = "Signs for us" });
        using var asPerson = await client.PostAsJsonAsync(url, new { party_type = "contact", party_id = person, role = "witness", name = "Stored name" });
        using var asUnnamed = await client.PostAsJsonAsync(url, new { party_type = "contact", party_id = unnamed, role = "other" });
        using var asSupplier = await client.PostAsJsonAsync(url, new { party_type = "supplier", party_id = supplier, role = "guarantor" });
        using var asUser = await client.PostAsJsonAsync(url, new { party_type = "user", party_id = world.Owner, role = "representative" });
        using var asExternal = await client.PostAsJsonAsync(url, new { party_type = "external", name = "Jane Notary", role = "witness" });
        using var again = await client.PostAsJsonAsync(url, new { party_type = "contact", party_id = contact, role = "guarantor" });
        using var listed = await client.GetAtAsync(url);

        Assert.Equal(HttpStatusCode.Created, asContact.StatusCode);
        var first = await asContact.ReportDataAsync();
        Assert.Equal(("contact", "Acme Legal", "signatory", "legal@example.com", "Signs for us"), (first.GetProperty("party_type").GetString(), first.GetProperty("name").GetString(), first.GetProperty("role").GetString(), first.GetProperty("email").GetString(), first.GetProperty("notes").GetString()));
        Assert.Equal("Mario Rossi", (await asPerson.ReportDataAsync()).GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, (await asUnnamed.ReportDataAsync()).GetProperty("name").ValueKind);
        Assert.Equal("PtCreate-SUP", (await asSupplier.ReportDataAsync()).GetProperty("name").GetString());
        Assert.False(string.IsNullOrEmpty((await asUser.ReportDataAsync()).GetProperty("name").GetString()));
        var external = await asExternal.ReportDataAsync();
        Assert.Equal(("Jane Notary", JsonValueKind.Null), (external.GetProperty("name").GetString(), external.GetProperty("party_id").ValueKind));
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.Equal(7, (await listed.ReportDataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task Create_RefusesTheSameRoleTwice_ButNotAnotherRoleOrParty()
    {
        var (world, supplier, contract) = await SeedAsync("PtDuplicate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Register}/supplier/{contract}/parties";

        using var first = await client.PostAsJsonAsync(url, new { party_type = "supplier", party_id = supplier, role = "guarantor" });
        using var duplicate = await client.PostAsJsonAsync(url, new { party_type = "supplier", party_id = supplier, role = "guarantor" });
        using var otherRole = await client.PostAsJsonAsync(url, new { party_type = "supplier", party_id = supplier, role = "witness" });
        using var external = await client.PostAsJsonAsync(url, new { party_type = "external", name = "Jane Notary", role = "witness" });
        using var externalAgain = await client.PostAsJsonAsync(url, new { party_type = "external", name = "JANE notary", role = "witness" });
        using var externalOther = await client.PostAsJsonAsync(url, new { party_type = "external", name = "John Notary", role = "witness" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("contract_register_party_role_exists", (await duplicate.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, otherRole.StatusCode);
        Assert.Equal(HttpStatusCode.Created, external.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, externalAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Created, externalOther.StatusCode);
    }

    [Fact]
    public async Task Create_ValidatesTheForm()
    {
        var (world, supplier, contract) = await SeedAsync("PtValidate");
        var other = await factory.SeedInvoicingWorldAsync("PtValidateOther");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Register}/supplier/{contract}/parties";

        using var empty = await client.PostAsJsonAsync(url, new { });
        using var badType = await client.PostAsJsonAsync(url, new { party_type = "robot", party_id = supplier, role = "boss" });
        using var externalWithId = await client.PostAsJsonAsync(url, new { party_type = "external", party_id = supplier, name = "x", role = "other" });
        using var externalNoName = await client.PostAsJsonAsync(url, new { party_type = "external", role = "other" });
        using var noId = await client.PostAsJsonAsync(url, new { party_type = "supplier", role = "other" });
        using var strangerContact = await client.PostAsJsonAsync(url, new { party_type = "contact", party_id = foreignContact, role = "other" });
        using var strangerSupplier = await client.PostAsJsonAsync(url, new { party_type = "supplier", party_id = Guid.NewGuid(), role = "other" });
        using var strangerUser = await client.PostAsJsonAsync(url, new { party_type = "user", party_id = other.Owner, role = "other" });
        using var longText = await client.PostAsJsonAsync(url, new { party_type = "external", name = new string('n', 256), role = "other", email = "nobody", notes = new string('x', 2001) });
        using var wrongTypes = await client.PostAsJsonAsync(url, new { party_type = 5, party_id = "no", role = 1, name = 3 });

        (await empty.ReadJsonAsync()).AssertErrors("party_type", "role");
        (await badType.ReadJsonAsync()).AssertErrors("party_type", "role");
        (await externalWithId.ReadJsonAsync()).AssertErrors("party_id");
        (await externalNoName.ReadJsonAsync()).AssertErrors("name");
        (await noId.ReadJsonAsync()).AssertErrors("party_id");
        (await strangerContact.ReadJsonAsync()).AssertErrors("party_id");
        (await strangerSupplier.ReadJsonAsync()).AssertErrors("party_id");
        (await strangerUser.ReadJsonAsync()).AssertErrors("party_id");
        (await longText.ReadJsonAsync()).AssertErrors("name", "email", "notes");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("party_type", "party_id", "role", "name");
    }

    [Fact]
    public async Task Delete_UnlinksAParty_AndRefusesUnknownOnes()
    {
        var (world, supplier, contract) = await SeedAsync("PtDelete");
        var (_, _, otherContract) = await SeedAsync("PtDeleteOther", world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Register}/supplier/{contract}/parties";
        using var created = await client.PostAsJsonAsync(url, new { party_type = "supplier", party_id = supplier, role = "guarantor" });
        var party = (await created.ReportDataAsync()).Id();

        using var wrongContract = await client.DeleteAtAsync($"{Register}/supplier/{otherContract}/parties/{party}");
        using var deleted = await client.DeleteAtAsync($"{url}/{party}");
        using var twice = await client.DeleteAtAsync($"{url}/{party}");
        using var customer = await client.DeleteAtAsync($"{Register}/customer/{contract}/parties/{party}");
        using var listed = await client.GetAtAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, wrongContract.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, twice.StatusCode);
        Assert.Equal("contract_register_party_not_found", (await twice.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal(0, (await listed.ReportDataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task Parties_RefuseUnknownAndCustomerContracts_AndOtherCompanies()
    {
        var (world, _, contract) = await SeedAsync("PtIsolation");
        var (_, _, foreign) = await SeedAsync("PtIsolationOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { party_type = "external", name = "x", role = "other" };

        using var unknown = await client.GetAtAsync($"{Register}/supplier/{Guid.NewGuid()}/parties");
        using var customer = await client.GetAtAsync($"{Register}/customer/{contract}/parties");
        using var customerCreate = await client.PostAsJsonAsync($"{Register}/customer/{contract}/parties", body);
        using var foreignList = await client.GetAtAsync($"{Register}/supplier/{foreign}/parties");
        using var foreignCreate = await client.PostAsJsonAsync($"{Register}/supplier/{foreign}/parties", body);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCreate.StatusCode);
    }

    [Fact]
    public async Task Parties_NeedAccessToTheContractsModule()
    {
        var (world, _, contract) = await SeedAsync("PtAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "PtMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        // Only the contract managers see the register: the grant opens it for reading without opening any write
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "PtReader", TenantRoles.Member, "contracts.read");
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        var url = $"{Register}/supplier/{contract}/parties";
        using var created = await owner.PostAsJsonAsync(url, new { party_type = "external", name = "x", role = "other" });
        var party = (await created.ReportDataAsync()).Id();

        using var memberList = await member.GetAtAsync(url);
        using var readerList = await reader.GetAtAsync(url);
        using var readerCreate = await reader.PostAsJsonAsync(url, new { party_type = "external", name = "y", role = "other" });
        using var readerDelete = await reader.DeleteAtAsync($"{url}/{party}");

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    private async Task<(CatalogWorld World, Guid Supplier, Guid Contract)> SeedAsync(string name, CatalogWorld? world = null)
    {
        var seeded = world ?? await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(seeded.Tenant, name + "-SUP", name + "-SUP");
        var contract = await factory.AddContractAsync(seeded.Tenant, supplier, name + "-1");
        return (seeded, supplier, contract);
    }
}
