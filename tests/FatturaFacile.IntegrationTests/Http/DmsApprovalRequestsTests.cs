// <copyright file="DmsApprovalRequestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The approval requests of the document manager over HTTP: visibility, filters and the single request.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsApprovalRequestsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/approval-requests";

    /// <summary>Each role lists the requests on the documents it may see: confidential ones, restricted ones and restricted folders are left out.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_LeavesOutTheDocumentsTheRoleCannotSee()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRequestsVisibility");
        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "acc", TenantRoles.Accountant);
        var (_, hrEmail) = await factory.AddMemberAsync(world.Tenant, "hr", "hr");
        var restricted = await factory.SeedFolderAsync(world.Tenant, "HR only", parent: null, "hr");
        var inner = await factory.SeedFolderAsync(world.Tenant, "HR inner", restricted);
        var open = await factory.SeedFolderAsync(world.Tenant, "Open");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.Role, null, "admin"));
        var plain = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Plain"), template, world.Owner);
        var inOpen = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "In open folder", folder: open), template, world.Owner);
        var secret = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Secret", confidential: true), template, world.Owner);
        var hrDoc = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "HR role", confidential: false, folder: null, "hr"), template, world.Owner);
        var folderDoc = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "In HR folder", folder: restricted), template, world.Owner);
        var innerDoc = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "In HR inner folder", folder: inner), template, world.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);
        using var hr = await factory.CreateBearerClientAsync(hrEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var ownerIds = (await (await owner.GetAsync(Route)).ReadJsonAsync()).DmsIds();
        var memberIds = (await (await member.GetAsync(Route)).ReadJsonAsync()).DmsIds();
        var accountantIds = (await (await accountant.GetAsync(Route)).ReadJsonAsync()).DmsIds();
        var hrIds = (await (await hr.GetAsync(Route)).ReadJsonAsync()).DmsIds();
        using var unauthorized = await anonymous.GetAsync(Route);

        Assert.Equal(6, ownerIds.Count);
        Assert.Equal(new[] { plain, inOpen }.Order(), memberIds.Order());
        Assert.Equal(new[] { plain, inOpen, secret, hrDoc, folderDoc, innerDoc }.Order(), hrIds.Order());
        Assert.Equal(new[] { plain, inOpen, secret }.Order(), accountantIds.Order());
        Assert.DoesNotContain(folderDoc, memberIds);
        Assert.DoesNotContain(innerDoc, memberIds);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The list is filtered by status, document and awaiting me, newest first, and paged.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_FiltersPagesAndChecksTheQuery()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRequestsFilters");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var userStep = await factory.SeedTemplateAsync(world.Tenant, "By user", true, (DmsApproverTypes.User, memberId, null));
        var roleStep = await factory.SeedTemplateAsync(world.Tenant, "By role", true, (DmsApproverTypes.Role, null, "member"));
        var otherStep = await factory.SeedTemplateAsync(world.Tenant, "By admin", true, (DmsApproverTypes.Role, null, "admin"));
        var firstDocument = await factory.SeedDocumentAsync(world.Tenant, "First");
        var first = await factory.SeedRequestAsync(world.Tenant, firstDocument, userStep, world.Owner);
        var second = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Second"), roleStep, world.Owner);
        var third = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Third"), otherStep, world.Owner);
        var own = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Own"), userStep, memberId);
        var done = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Done"), userStep, world.Owner, status: DmsApprovalStatuses.Approved);
        var detached = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Detached"), templateId: null, world.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var all = (await (await owner.GetAsync(Route)).ReadJsonAsync()).DmsIds();
        var approved = (await (await owner.GetAsync(Route + "?status=approved")).ReadJsonAsync()).DmsIds();
        var byDocument = (await (await owner.GetAsync(Route + $"?document_id={firstDocument}")).ReadJsonAsync()).DmsIds();
        var awaiting = (await (await member.GetAsync(Route + "?awaiting_me=1")).ReadJsonAsync()).DmsIds();
        var awaitingText = (await (await member.GetAsync(Route + "?awaiting_me=true")).ReadJsonAsync()).DmsIds();
        var notAwaiting = (await (await member.GetAsync(Route + "?awaiting_me=0")).ReadJsonAsync()).DmsIds();
        var ownerAwaiting = (await (await owner.GetAsync(Route + "?awaiting_me=1")).ReadJsonAsync()).DmsIds();
        var page = await (await owner.GetAsync(Route + "?per_page=2&page=2")).ReadJsonAsync();
        using var badStatus = await owner.GetAsync(Route + "?status=bogus");
        using var badDocument = await owner.GetAsync(Route + "?document_id=nope");
        using var badFlag = await owner.GetAsync(Route + "?awaiting_me=maybe");
        var row = (await (await owner.GetAsync(Route + "?status=approved")).ReadJsonAsync()).GetProperty("data")[0];

        Assert.Equal(6, all.Count);
        Assert.Equal(done, Assert.Single(approved));
        Assert.Equal(first, Assert.Single(byDocument));
        Assert.Equal(new[] { first, second }.Order(), awaiting.Order());
        Assert.Equal(awaiting.Order(), awaitingText.Order());
        Assert.Equal(6, notAwaiting.Count);
        Assert.Empty(ownerAwaiting);
        Assert.Equal(2, page.GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.True((await badStatus.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDocument.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        Assert.Equal("Done", row.GetProperty("document_title").GetString());
        Assert.Equal("approved", row.GetProperty("status").GetString());
        Assert.Contains(own, all);
        Assert.Contains(third, all);
        Assert.Contains(detached, all);
    }

    /// <summary>A request is shown with its current step and decisions; an invisible or unknown one is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheRequestWithItsStep()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRequestsShow");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.User, memberId, null), (DmsApproverTypes.Role, null, "admin"));
        var document = await factory.SeedDocumentAsync(world.Tenant, "Contract");
        var secret = await factory.SeedDocumentAsync(world.Tenant, "Secret", confidential: true);
        var request = await factory.SeedRequestAsync(world.Tenant, document, template, world.Owner, totalSteps: 2);
        var hidden = await factory.SeedRequestAsync(world.Tenant, secret, template, world.Owner, totalSteps: 2);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var shown = (await (await member.GetAsync($"{Route}/{request}")).ReadJsonAsync()).GetProperty("data");
        using var invisible = await member.GetAsync($"{Route}/{hidden}");
        using var asOwner = await owner.GetAsync($"{Route}/{hidden}");
        using var missing = await member.GetAsync($"{Route}/{Guid.NewGuid()}");

        Assert.Equal(request, shown.GetProperty("id").GetGuid());
        Assert.Equal("Contract", shown.GetProperty("document_title").GetString());
        Assert.Equal("pending", shown.GetProperty("status").GetString());
        Assert.Equal(1, shown.GetProperty("current_step").GetInt32());
        Assert.Equal(2, shown.GetProperty("total_steps").GetInt32());
        var step = shown.GetProperty("current_step_detail");
        Assert.Equal(1, step.GetProperty("position").GetInt32());
        Assert.Equal("user", step.GetProperty("approver_type").GetString());
        Assert.Equal(memberId, step.GetProperty("approver_user_id").GetGuid());
        Assert.Equal(0, shown.GetProperty("decisions").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.OK, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
