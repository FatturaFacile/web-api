// <copyright file="ArubaFinancialCommunicationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The financial communications sent through Aruba, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaFinancialCommunicationsTests(ArubaFactory factory) : IClassFixture<ArubaFactory>
{
    private const string Communications = ArubaTestSupport.Root + "/financial-communications";

    /// <summary>A file is sent, read again until it is completed, and its proof of preservation is fetched once and kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Communication_IsSentRefreshedAndItsProofKept()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaComfin");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.UploadCommunicationAsync("DTE", [1, 2, 3], "agent-1");
        var sent = await created.DataAsync(HttpStatusCode.Created);
        var id = sent.Id();
        using var proofEarly = await client.GetAtAsync($"{Communications}/{id}/pdd");
        using var shown = await client.GetAtAsync($"{Communications}/{id}");
        using var refreshed = await client.PostJsonAsync($"{Communications}/{id}/refresh", new { });
        var completed = await refreshed.DataAsync();
        using var proof = await client.GetAtAsync($"{Communications}/{id}/pdd");
        using var proofAgain = await client.GetAtAsync($"{Communications}/{id}/pdd");
        using var afterwards = await client.GetAtAsync($"{Communications}/{id}");
        using var settled = await client.PostJsonAsync($"{Communications}/{id}/refresh", new { });
        using var list = await client.GetAtAsync(Communications);

        Assert.Equal("DTE", sent.GetProperty("comunication_type").GetString());
        Assert.Equal("submitted", sent.GetProperty("status").GetString());
        Assert.StartsWith("SIM-CF-", sent.GetProperty("request_id").GetString(), StringComparison.Ordinal);
        Assert.Equal("comunicazione.zip", sent.GetProperty("file_name").GetString());
        Assert.False(sent.GetProperty("has_pdd").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, proofEarly.StatusCode);
        Assert.Equal("aruba_pdd_not_available", (await proofEarly.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(id, (await shown.DataAsync()).Id());
        Assert.Equal("completed", completed.GetProperty("status").GetString());
        Assert.Equal("OK", completed.GetProperty("result").GetString());
        Assert.True(completed.GetProperty("pdd_available").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, completed.GetProperty("receipt_at").ValueKind);
        Assert.Equal("application/pdf", proof.Content.Headers.ContentType!.MediaType);
        var bytes = await proof.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF-1.4", Encoding.UTF8.GetString(bytes), StringComparison.Ordinal);
        Assert.Equal(bytes, await proofAgain.Content.ReadAsByteArrayAsync());
        Assert.True((await afterwards.DataAsync()).GetProperty("has_pdd").GetBoolean());
        Assert.Equal("completed", (await settled.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    /// <summary>A communication that Aruba refuses keeps the error.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Communication_KeepsTheErrorOfAruba()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaComfinError");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.UploadCommunicationAsync("ANN", [9]);
        var requestId = (await created.DataAsync(HttpStatusCode.Created)).GetProperty("request_id").GetString()!;
        using var listed = await client.GetAtAsync(Communications);
        var id = (await listed.DataAsync()).EnumerateArray().Single().Id();
        factory.Gateway().SetFinancialState(requestId, new ArubaFinancialState("error", null, null, null, null, PddAvailable: false, Error: "Refused by the Tax Agency"));

        using var refreshed = await client.PostJsonAsync($"{Communications}/{id}/refresh", new { });

        var failed = await refreshed.DataAsync();
        Assert.Equal("error", failed.GetProperty("status").GetString());
        Assert.Equal("Refused by the Tax Agency", failed.GetProperty("error").GetString());
        Assert.False(failed.GetProperty("pdd_available").GetBoolean());
    }

    /// <summary>The proof is not found when it is not available, or when the stored copy is gone and Aruba has none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proof_IsNotFoundWhenItIsNotAvailable()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaComfinProof");
        var vanished = await factory.AddFinancialCommunicationAsync(world.Tenant, c => c.PddPath = "missing/folder/pdd.pdf");
        var withoutRequest = await factory.AddFinancialCommunicationAsync(world.Tenant, c => c.PddAvailable = true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var gone = await client.GetAtAsync($"{Communications}/{vanished}/pdd");
        using var noRequest = await client.GetAtAsync($"{Communications}/{withoutRequest}/pdd");
        using var unknown = await client.GetAtAsync($"{Communications}/{Guid.NewGuid()}/pdd");

        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noRequest.StatusCode);
        Assert.Equal("aruba_financial_communication_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The upload is checked: type, file, size and user.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Communication_ValidatesTheUpload()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaComfinInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.UploadCommunicationAsync(null, null);
        using var type = await client.UploadCommunicationAsync("XYZ", [1]);
        using var large = await client.UploadCommunicationAsync("DTR", new byte[ArubaFactory.MaxFileBytes + 1]);
        using var user = await client.UploadCommunicationAsync("DTR", [1], new string('u', 191));

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("comunication_type") && emptyBody.HasError("file"));
        Assert.True((await type.ReadJsonAsync()).HasError("comunication_type"));
        Assert.True((await large.ReadJsonAsync()).HasError("file"));
        Assert.True((await user.ReadJsonAsync()).HasError("aruba_user_id"));
    }

    /// <summary>A failure of Aruba is a bad gateway and nothing is recorded; refreshing reads the failure too.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Communication_ReportsAnArubaOutage()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaComfinOutage");
        var open = await factory.AddFinancialCommunicationAsync(world.Tenant, c =>
        {
            c.RequestId = "SIM-CF-OPEN";
            c.Status = ArubaFinancialCommunicationStatuses.Submitted;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        factory.Gateway().Outage = "Aruba is down.";

        try
        {
            using var response = await client.UploadCommunicationAsync("DTE", [1]);
            using var refresh = await client.PostJsonAsync($"{Communications}/{open}/refresh", new { });

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
            Assert.Equal(HttpStatusCode.BadGateway, refresh.StatusCode);
        }
        finally
        {
            factory.Gateway().Outage = null;
        }
    }

    /// <summary>The routes need a session and the invoicing module, writes need write access, and another company's rows are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Communications_AreProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaComfinAccess");
        var foreign = await factory.AddFinancialCommunicationAsync(world.Foreign);
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Communications);
        using var forbidden = await denied.GetAtAsync(Communications);
        using var forbiddenWrite = await denied.UploadCommunicationAsync("DTE", [1]);
        using var readOnly = await reader.UploadCommunicationAsync("DTE", [1]);
        using var read = await reader.GetAtAsync(Communications);
        using var otherCompany = await owner.GetAtAsync($"{Communications}/{foreign}");
        using var otherCompanyRefresh = await owner.PostJsonAsync($"{Communications}/{foreign}/refresh", new { });
        using var missing = await owner.GetAtAsync($"{Communications}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompanyRefresh.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
