// <copyright file="ContractRegisterAlertsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The alerts of the contract register: the list (open ones by default), the contract each one belongs to, the acknowledgement,
/// the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractRegisterAlertsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Alerts = "/api/v1/contract-register/alerts";

    [Fact]
    public async Task Index_ListsTheOpenAlertsSoonestFirst_LabelledWithTheirContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("AlIndex");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "AlIndex-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "AlIndex-1");
        var later = await SeedAlertAsync(world.Tenant, "supplier", contract, new DateOnly(2027, 3, 1));
        var sooner = await SeedAlertAsync(world.Tenant, "supplier", contract, new DateOnly(2027, 2, 1));
        var unknownContract = await SeedAlertAsync(world.Tenant, "customer", Guid.NewGuid(), new DateOnly(2027, 4, 1));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var ack = await client.PostAsJsonAsync($"{Alerts}/{later}/acknowledge", new { });

        using var open = await client.GetAtAsync(Alerts);
        using var acknowledged = await client.GetAtAsync($"{Alerts}?status=acknowledged");
        using var sorted = await client.GetAtAsync($"{Alerts}?sort_by=due_on&sort_dir=desc");
        using var values = await client.GetAtAsync($"{Alerts}?grid_group_by=alert_type&grid_values=alert_type");

        var rows = (await open.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        string[] ids = [.. rows.Select(r => r.GetProperty("id").GetString()!)];
        Assert.Equal([sooner.ToString(), unknownContract.ToString()], ids);
        Assert.Equal(("AlIndex-1", "Master agreement", "notice_deadline", "open", false), (rows[0].GetProperty("contract_number").GetString(), rows[0].GetProperty("contract_title").GetString(), rows[0].GetProperty("alert_type").GetString(), rows[0].GetProperty("status").GetString(), rows[0].GetProperty("is_acknowledged").GetBoolean()));
        Assert.Equal("2027-02-01", rows[0].GetProperty("due_on").GetString());
        Assert.Equal(JsonValueKind.Null, rows[1].GetProperty("contract_number").ValueKind);
        var done = (await acknowledged.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.Equal((later.ToString(), true), (done.GetProperty("id").GetString(), done.GetProperty("is_acknowledged").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Acknowledge_MarksTheAlert_AndAcknowledgingAgainKeepsItAcknowledged()
    {
        var world = await factory.SeedInvoicingWorldAsync("AlAck");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "AlAck-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "AlAck-1");
        var alert = await SeedAlertAsync(world.Tenant, "supplier", contract, new DateOnly(2027, 5, 1));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostAsJsonAsync($"{Alerts}/{alert}/acknowledge", new { });
        using var second = await client.PostAsJsonAsync($"{Alerts}/{alert}/acknowledge", new { });
        using var openAfter = await client.GetAtAsync(Alerts);

        var data = await first.ReportDataAsync();
        Assert.Equal(("acknowledged", true, "AlAck-1"), (data.GetProperty("status").GetString(), data.GetProperty("is_acknowledged").GetBoolean(), data.GetProperty("contract_number").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("acknowledged_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Empty((await openAfter.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Alerts_AreIsolatedBetweenCompanies_AndUnknownOnesAnswerNotFound()
    {
        var world = await factory.SeedInvoicingWorldAsync("AlIsolation");
        var other = await factory.SeedInvoicingWorldAsync("AlIsolationOther");
        var alert = await SeedAlertAsync(world.Tenant, "supplier", Guid.NewGuid(), new DateOnly(2027, 6, 1));
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var cross = await foreign.PostAsJsonAsync($"{Alerts}/{alert}/acknowledge", new { });
        using var unknown = await foreign.PostAsJsonAsync($"{Alerts}/{Guid.NewGuid()}/acknowledge", new { });
        using var listed = await foreign.GetAtAsync(Alerts);

        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Empty((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Alerts_NeedAccessToTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("AlAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "AlMember", TenantRoles.Member);
        var alert = await SeedAlertAsync(world.Tenant, "supplier", Guid.NewGuid(), new DateOnly(2027, 7, 1));
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        // Only the contract managers see the register: the grant opens it for reading without opening any write
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "AlReader", TenantRoles.Member, "contracts.read");
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var memberList = await member.GetAtAsync(Alerts);
        using var readerList = await reader.GetAtAsync(Alerts);
        using var readerAck = await reader.PostAsJsonAsync($"{Alerts}/{alert}/acknowledge", new { });
        using var anonymousList = await anonymous.GetAtAsync(Alerts);

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerAck.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private Task<Guid> SeedAlertAsync(Guid tenant, string kind, Guid contract, DateOnly dueOn) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = new ContractAlert(kind, contract, "notice_deadline", dueOn);
            alert.AssignTenant(tenant);
            _ = ctx.Set<ContractAlert>().Add(alert);
            _ = await ctx.SaveChangesAsync();
            return alert.Id;
        });
}
