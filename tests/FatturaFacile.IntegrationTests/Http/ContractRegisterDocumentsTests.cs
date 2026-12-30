// <copyright file="ContractRegisterDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The attachments of a contract of the register. The document management module is not ported, so the library is the pending
/// stand-in: the list is empty, no document can be attached and none can be detached.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractRegisterDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Register = "/api/v1/contract-register";

    [Fact]
    public async Task List_IsEmpty_AndRefusesUnknownAndCustomerContracts()
    {
        var (world, contract) = await SeedAsync("DcList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var listed = await client.GetAtAsync($"{Register}/supplier/{contract}/documents");
        using var unknown = await client.GetAtAsync($"{Register}/supplier/{Guid.NewGuid()}/documents");
        using var customer = await client.GetAtAsync($"{Register}/customer/{contract}/documents");

        Assert.Equal(0, (await listed.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
    }

    [Fact]
    public async Task Attach_ValidatesTheForm_AndRefusesADocumentTheLibraryDoesNotKnow()
    {
        var (world, contract) = await SeedAsync("DcAttach");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var url = $"{Register}/supplier/{contract}/documents";

        using var empty = await client.PostAsJsonAsync(url, new { });
        using var wrongType = await client.PostAsJsonAsync(url, new { document_id = "nope" });
        using var unknownDocument = await client.PostAsJsonAsync(url, new { document_id = Guid.NewGuid() });
        using var unknownContract = await client.PostAsJsonAsync($"{Register}/supplier/{Guid.NewGuid()}/documents", new { document_id = Guid.NewGuid() });
        using var customer = await client.PostAsJsonAsync($"{Register}/customer/{contract}/documents", new { document_id = Guid.NewGuid() });

        (await empty.ReadJsonAsync()).AssertErrors("document_id");
        (await wrongType.ReadJsonAsync()).AssertErrors("document_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownDocument.StatusCode);
        (await unknownDocument.ReadJsonAsync()).AssertErrors("document_id");
        Assert.Equal(HttpStatusCode.NotFound, unknownContract.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
    }

    [Fact]
    public async Task Detach_RefusesADocumentThatIsNotAttached_AndUnknownContracts()
    {
        var (world, contract) = await SeedAsync("DcDetach");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var document = Guid.NewGuid();

        using var notAttached = await client.DeleteAtAsync($"{Register}/supplier/{contract}/documents/{document}");
        using var unknownContract = await client.DeleteAtAsync($"{Register}/supplier/{Guid.NewGuid()}/documents/{document}");
        using var customer = await client.DeleteAtAsync($"{Register}/customer/{contract}/documents/{document}");

        Assert.Equal(HttpStatusCode.NotFound, notAttached.StatusCode);
        Assert.Equal("contract_register_document_not_found", (await notAttached.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownContract.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
    }

    [Fact]
    public async Task Documents_NeedAccessToTheContractsModule()
    {
        var (world, contract) = await SeedAsync("DcAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "DcMember", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        // Only the contract managers see the register: the grant opens it for reading without opening any write
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "DcReader", TenantRoles.Member, "contracts.read");
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        var url = $"{Register}/supplier/{contract}/documents";

        using var memberList = await member.GetAtAsync(url);
        using var readerList = await reader.GetAtAsync(url);
        using var readerAttach = await reader.PostAsJsonAsync(url, new { document_id = Guid.NewGuid() });
        using var readerDetach = await reader.DeleteAtAsync($"{url}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerAttach.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDetach.StatusCode);
    }

    private async Task<(CatalogWorld World, Guid Contract)> SeedAsync(string name)
    {
        var world = await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(world.Tenant, name + "-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, name + "-1");
        return (world, contract);
    }
}
