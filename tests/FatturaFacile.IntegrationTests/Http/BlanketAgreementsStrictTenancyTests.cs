// <copyright file="BlanketAgreementsStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BlanketAgreementsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BlanketAgreementsStrictTenancyTests(ApiFactory factory, TenantContextTests.StrictFactory strict)
    : IClassFixture<ApiFactory>, IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await strict.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var index = await client.GetAtAsync(Root);
        using var store = await client.PostAsJsonAsync(Root, new { });
        using var show = await client.GetAtAsync(path);
        using var callOff = await client.PostActionAsync(path + "/call-off");

        foreach (var response in new[] { index, store, show, callOff })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task AnotherTenantsAgreement_IsHiddenAndNeverChanged()
    {
        var world = await factory.SeedCatalogWorldAsync("BaTenancy");
        var other = await factory.SeedCatalogWorldAsync("BaTenancyOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var own = await client.CreateActiveAgreementAsync(Body(contact));
        var foreign = await otherClient.CreateActiveAgreementAsync(Body(foreignContact));
        var foreignPath = $"{Root}/{foreign.Id()}";

        using var show = await client.GetAtAsync(foreignPath);
        using var put = await client.PutAsJsonAsync(foreignPath, new { notes = "Hijacked" });
        using var activate = await client.PostActionAsync(foreignPath + "/activate");
        using var suspend = await client.PostActionAsync(foreignPath + "/suspend");
        using var close = await client.PostActionAsync(foreignPath + "/close");
        using var renew = await client.PostActionAsync(foreignPath + "/renew");
        using var callOff = await client.PostActionAsync(foreignPath + "/call-off", CallOffBody(Release(own.LineIds()[0], quantity: 1m)));
        using var foreignLine = await client.PostActionAsync($"{Root}/{own.Id()}/call-off", CallOffBody(Release(foreign.LineIds()[0], quantity: 1m)));
        using var index = await client.GetAtAsync(Root);
        using var otherIndex = await otherClient.GetAtAsync(Root);
        using var foreignContactStore = await client.PostAsJsonAsync(Root, Body(foreignContact));
        using var foreignContactUpdate = await client.PutAsJsonAsync($"{Root}/{own.Id()}", new { contact_id = foreignContact });
        var untouched = await otherClient.GetAgreementAsync(foreign.Id());
        var ownUntouched = await client.GetAgreementAsync(own.Id());

        foreach (var response in new[] { show, put, activate, suspend, close, renew, callOff })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignLine.StatusCode);
        Assert.True((await foreignLine.ReadJsonAsync()).HasError("lines.0.blanket_agreement_line_id"));
        Assert.Equal([own.Id()], (await index.ReadJsonAsync()).Strings("id"));
        Assert.Equal([foreign.Id()], (await otherIndex.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignContactStore.StatusCode);
        Assert.True((await foreignContactStore.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignContactUpdate.StatusCode);
        Assert.True((await foreignContactUpdate.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal(("active", "Frame contract", 0m), (untouched.GetProperty("status").GetString(), untouched.GetProperty("notes").GetString(), untouched.GetProperty("total_called_off_amount").AsDecimal()));
        Assert.Equal(("active", 0m), (ownUntouched.GetProperty("status").GetString(), ownUntouched.GetProperty("total_called_off_amount").AsDecimal()));
    }

    [Fact]
    public async Task EachTenantNumbersItsOwnAgreementsAndCallOffsStayInTheTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("BaNumbers");
        var other = await factory.SeedCatalogWorldAsync("BaNumbersOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var own = await client.CreateActiveAgreementAsync(Body(contact));
        var foreign = await otherClient.CreateActiveAgreementAsync(Body(foreignContact));
        var order = await otherClient.CallOffAgreementAsync(foreign.Id(), Release(foreign.LineIds()[0], quantity: 5m));
        using var showOrder = await client.GetAtAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}");
        var ownAfter = await client.GetAgreementAsync(own.Id());

        Assert.Equal(own.GetProperty("agreement_number").GetString(), foreign.GetProperty("agreement_number").GetString());
        Assert.Equal(HttpStatusCode.NotFound, showOrder.StatusCode);
        Assert.Equal(0m, ownAfter.GetProperty("total_called_off_amount").AsDecimal());
    }
}
