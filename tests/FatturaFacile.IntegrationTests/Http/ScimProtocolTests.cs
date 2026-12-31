// <copyright file="ScimProtocolTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ScimProtocolTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string ScimMediaType = "application/scim+json";

    public static TheoryData<string> Paths =>
    [
        ScimTestSupport.Root + "/Users",
        ScimTestSupport.Root + "/Groups",
        ScimTestSupport.Root + "/ServiceProviderConfig",
        ScimTestSupport.Root + "/ResourceTypes",
        ScimTestSupport.Root + "/Schemas",
    ];

    [Theory]
    [MemberData(nameof(Paths))]
    public async Task WithoutAValidToken_IsUnauthorizedInTheScimErrorFormat(string path)
    {
        using var anonymous = factory.CreateScimClient(token: null);
        using var wrong = factory.CreateScimClient(new string('a', 64));

        using var first = await anonymous.GetAtAsync(path);
        using var second = await wrong.GetAtAsync(path);
        var body = await second.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(ScimMediaType, second.Content.Headers.ContentType?.MediaType);
        Assert.Equal("urn:ietf:params:scim:api:messages:2.0:Error", body.GetProperty("schemas")[0].GetString());
    }

    [Fact]
    public async Task AUserSessionIsNotAScimCredential()
    {
        var world = await factory.SeedIamWorldAsync("scim-session");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync(ScimTestSupport.Root + "/Users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Discovery_DescribesTheService()
    {
        var world = await factory.SeedIamWorldAsync("scim-discovery");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));

        using var config = await scim.GetAtAsync(ScimTestSupport.Root + "/ServiceProviderConfig");
        using var types = await scim.GetAtAsync(ScimTestSupport.Root + "/ResourceTypes");
        using var schemas = await scim.GetAtAsync(ScimTestSupport.Root + "/Schemas");
        using var user = await scim.GetAtAsync(ScimTestSupport.Root + "/Schemas/urn:ietf:params:scim:schemas:core:2.0:User");
        using var missing = await scim.GetAtAsync(ScimTestSupport.Root + "/Schemas/nope");

        Assert.Equal(HttpStatusCode.OK, config.StatusCode);
        Assert.True((await config.ReadJsonAsync()).GetProperty("patch").GetProperty("supported").GetBoolean());
        Assert.Equal(2, (await types.ReadJsonAsync()).GetProperty("totalResults").GetInt32());
        Assert.Equal(2, (await schemas.ReadJsonAsync()).GetProperty("totalResults").GetInt32());
        Assert.Equal(HttpStatusCode.OK, user.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Users_AreProvisionedReadReplacedPatchedAndRemoved()
    {
        var world = await factory.SeedIamWorldAsync("scim-users");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        var email = $"scim-{Guid.NewGuid():N}@api.test";

        using var created = await scim.PostAsync(new Uri(ScimTestSupport.Root + "/Users", UriKind.Relative), ScimTestSupport.ScimBody(ScimTestSupport.UserBody(email)));
        var user = await created.ReadJsonAsync();
        var id = user.GetProperty("id").GetString()!;
        var path = $"{ScimTestSupport.Root}/Users/{id}";
        using var duplicate = await scim.PostAsync(new Uri(ScimTestSupport.Root + "/Users", UriKind.Relative), ScimTestSupport.ScimBody(ScimTestSupport.UserBody(email.ToUpperInvariant())));
        using var read = await scim.GetAtAsync(path);
        using var listed = await scim.GetAtAsync(ScimTestSupport.Root + $"/Users?filter=userName eq \"{email}\"");
        using var replaced = await scim.PutAsync(new Uri(path, UriKind.Relative), ScimTestSupport.ScimBody(ScimTestSupport.UserBody(email, active: false)));
        using var patched = await scim.PatchAsync(new Uri(path, UriKind.Relative), ScimTestSupport.ScimBody(ScimTestSupport.PatchBody("active", true)));
        using var removed = await scim.DeleteAsync(new Uri(path, UriKind.Relative));
        using var gone = await scim.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith(path, created.Headers.Location!.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(ScimMediaType, created.Content.Headers.ContentType?.MediaType);
        Assert.True(user.GetProperty("active").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("uniqueness", (await duplicate.ReadJsonAsync()).GetProperty("scimType").GetString());
        Assert.Equal(email, (await read.ReadJsonAsync()).GetProperty("userName").GetString());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("totalResults").GetInt32());
        Assert.False((await replaced.ReadJsonAsync()).GetProperty("active").GetBoolean());
        Assert.True((await patched.ReadJsonAsync()).GetProperty("active").GetBoolean());
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Users_RejectInvalidDocumentsAndFilters()
    {
        var world = await factory.SeedIamWorldAsync("scim-users-400");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));

        using var invalid = await scim.PostAsync(new Uri(ScimTestSupport.Root + "/Users", UriKind.Relative), ScimTestSupport.ScimBody(new { userName = "not-an-email" }));
        using var filter = await scim.GetAtAsync(ScimTestSupport.Root + "/Users?filter=userName co \"x\"");
        using var unknown = await scim.GetAtAsync($"{ScimTestSupport.Root}/Users/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal("invalidValue", (await invalid.ReadJsonAsync()).GetProperty("scimType").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, filter.StatusCode);
        Assert.Equal("invalidFilter", (await filter.ReadJsonAsync()).GetProperty("scimType").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task DocumentsThatAreNotObjects_AreRejectedAsBadRequests()
    {
        var world = await factory.SeedIamWorldAsync("scim-not-object");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        var users = new Uri(ScimTestSupport.Root + "/Users", UriKind.Relative);
        var owner = new Uri($"{ScimTestSupport.Root}/Users/{world.OwnerId}", UriKind.Relative);

        using var user = await scim.PostAsync(users, ScimTestSupport.ScimBody(Array.Empty<object>()));
        using var group = await scim.PostAsync(new Uri(ScimTestSupport.Root + "/Groups", UriKind.Relative), ScimTestSupport.ScimBody("Finance"));
        using var patch = await scim.PatchAsync(owner, ScimTestSupport.ScimBody(Array.Empty<object>()));
        using var operation = await scim.PatchAsync(owner, ScimTestSupport.ScimBody(new { Operations = new[] { "x" } }));

        Assert.Equal(HttpStatusCode.BadRequest, user.StatusCode);
        Assert.Equal("invalidValue", (await user.ReadJsonAsync()).GetProperty("scimType").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, group.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, patch.StatusCode);
        Assert.InRange((int)operation.StatusCode, 200, 499);
    }

    [Fact]
    public async Task Users_ListIsPagedAndLimitedToTheTenant()
    {
        var world = await factory.SeedIamWorldAsync("scim-users-page");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));

        var page = await scim.GetJsonAtAsync(ScimTestSupport.Root + "/Users?startIndex=2&count=1");
        var everyone = await scim.GetJsonAtAsync(ScimTestSupport.Root + "/Users");

        Assert.Equal(3, everyone.GetProperty("totalResults").GetInt32());
        Assert.Equal(1, page.GetProperty("itemsPerPage").GetInt32());
        Assert.Equal(2, page.GetProperty("startIndex").GetInt32());
        Assert.DoesNotContain(
            everyone.GetProperty("Resources").EnumerateArray(),
            u => string.Equals(u.GetProperty("userName").GetString(), world.StrangerEmail, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task TheOwnerOfTheTenantCannotBeChanged()
    {
        var world = await factory.SeedIamWorldAsync("scim-owner");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        var path = $"{ScimTestSupport.Root}/Users/{world.OwnerId}";

        using var deactivate = await scim.PatchAsync(new Uri(path, UriKind.Relative), ScimTestSupport.ScimBody(ScimTestSupport.PatchBody("active", false)));
        using var remove = await scim.DeleteAsync(new Uri(path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Forbidden, deactivate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, remove.StatusCode);
    }

    [Fact]
    public async Task ATokenOnlyReachesItsOwnTenant()
    {
        var world = await factory.SeedIamWorldAsync("scim-iso");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        using var foreignScim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.StrangerEmail));
        var own = await scim.CreateScimUserAsync($"iso-{Guid.NewGuid():N}@api.test");
        var ownPath = $"{ScimTestSupport.Root}/Users/{own.GetProperty("id").GetString()}";
        var foreignPath = $"{ScimTestSupport.Root}/Users/{world.StrangerId}";

        using var readForeign = await scim.GetAtAsync(foreignPath);
        using var deleteForeign = await scim.DeleteAsync(new Uri(foreignPath, UriKind.Relative));
        using var patchForeign = await scim.PatchAsync(new Uri(foreignPath, UriKind.Relative), ScimTestSupport.ScimBody(ScimTestSupport.PatchBody("active", false)));
        using var foreignReadsOwn = await foreignScim.GetAtAsync(ownPath);
        using var stillThere = await scim.GetAtAsync(ownPath);

        Assert.Equal(HttpStatusCode.NotFound, readForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, patchForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignReadsOwn.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillThere.StatusCode);
    }

    [Fact]
    public async Task Groups_GiveTheirMembersTheMappedRole()
    {
        var world = await factory.SeedIamWorldAsync("scim-groups");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        using var mapping = await owner.PutAsJsonAsync(ScimTestSupport.Settings + "/group-mappings", new { group_name = "Finance", role = "accountant" });
        var member = await scim.CreateScimUserAsync($"grp-{Guid.NewGuid():N}@api.test");
        var memberId = member.GetProperty("id").GetString()!;
        const string groupsPath = ScimTestSupport.Root + "/Groups";
        var groupId = (await mapping.ReadJsonAsync()).GetProperty("data").Id();
        var path = $"{groupsPath}/{groupId}";

        using var read = await scim.GetAtAsync(path);
        using var add = await scim.PatchAsync(
            new Uri(path, UriKind.Relative),
            ScimTestSupport.ScimBody(new { Operations = new[] { new { op = "add", path = "members", value = new[] { new { value = memberId } } } } }));
        var afterAdd = await add.ReadJsonAsync();
        using var filtered = await scim.GetAtAsync(groupsPath + "?filter=displayName eq \"finance\"");
        using var remove = await scim.PatchAsync(
            new Uri(path, UriKind.Relative),
            ScimTestSupport.ScimBody(new { Operations = new[] { new { op = "remove", path = $"members[value eq \"{memberId}\"]" } } }));
        var afterRemove = await remove.ReadJsonAsync();

        Assert.Equal(0, (await read.ReadJsonAsync()).GetProperty("members").GetArrayLength());
        Assert.Equal(memberId, afterAdd.GetProperty("members")[0].GetProperty("value").GetString());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("totalResults").GetInt32());
        Assert.Equal(0, afterRemove.GetProperty("members").GetArrayLength());
    }

    [Fact]
    public async Task Groups_AreCreatedReplacedAndDeleted()
    {
        var world = await factory.SeedIamWorldAsync("scim-groups-crud");
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        const string groupsPath = ScimTestSupport.Root + "/Groups";
        var member = await scim.CreateScimUserAsync($"crud-{Guid.NewGuid():N}@api.test");
        var body = new { schemas = new[] { "urn:ietf:params:scim:schemas:core:2.0:Group" }, displayName = "Everyone" };

        using var created = await scim.PostAsync(new Uri(groupsPath, UriKind.Relative), ScimTestSupport.ScimBody(body));
        var group = await created.ReadJsonAsync();
        var path = $"{groupsPath}/{group.GetProperty("id").GetString()}";
        using var duplicate = await scim.PostAsync(new Uri(groupsPath, UriKind.Relative), ScimTestSupport.ScimBody(body));
        using var replaced = await scim.PutAsync(
            new Uri(path, UriKind.Relative),
            ScimTestSupport.ScimBody(new { displayName = "Everyone", members = new[] { new { value = member.GetProperty("id").GetString() } } }));
        using var invalid = await scim.PostAsync(new Uri(groupsPath, UriKind.Relative), ScimTestSupport.ScimBody(new { }));
        using var deleted = await scim.DeleteAsync(new Uri(path, UriKind.Relative));
        using var gone = await scim.GetAtAsync(path);
        using var deleteAgain = await scim.DeleteAsync(new Uri(path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        // "Everyone" is not mapped, so it holds the default role: the member of the company and the provisioned one
        Assert.Equal(2, (await replaced.ReadJsonAsync()).GetProperty("members").GetArrayLength());
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteAgain.StatusCode);
    }

    [Fact]
    public async Task Groups_OfAnotherTenantAreNotFound()
    {
        var world = await factory.SeedIamWorldAsync("scim-groups-iso");
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);
        using var scim = factory.CreateScimClient(await factory.IssueScimTokenAsync(world.OwnerEmail));
        using var mapping = await stranger.PutAsJsonAsync(ScimTestSupport.Settings + "/group-mappings", new { group_name = "Foreign", role = "member" });
        var path = $"{ScimTestSupport.Root}/Groups/{(await mapping.ReadJsonAsync()).GetProperty("data").Id()}";

        using var read = await scim.GetAtAsync(path);
        using var delete = await scim.DeleteAsync(new Uri(path, UriKind.Relative));
        var list = await scim.GetJsonAtAsync(ScimTestSupport.Root + "/Groups");

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(0, list.GetProperty("totalResults").GetInt32());
    }
}
