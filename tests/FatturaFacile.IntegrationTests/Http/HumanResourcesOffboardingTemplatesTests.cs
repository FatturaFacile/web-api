// <copyright file="HumanResourcesOffboardingTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The offboarding templates over HTTP: creation, validation, listing apart from the onboarding templates, change and deletion.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesOffboardingTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Templates = Hr + "/offboarding-templates";

    /// <summary>Templates are created, validated, listed apart from the onboarding ones, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreCreated_Validated_Listed_Changed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOffboardingTemplates");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var standard = await owner.CreateAsync(Templates, new
        {
            name = "Standard exit",
            tasks = new object[]
            {
                new { title = "Return the laptop", code = "asset_return", due_after_days = 0 },
                new { title = "Revoke the accesses", code = "access_revocation", due_after_days = -2 },
                new { title = "Say goodbye" },
            },
        });
        var onboarding = await owner.CreateAsync($"{Hr}/onboarding-templates", new { name = "Office starter", tasks = new[] { new { title = "Laptop", due_after_days = 1 } } });
        Assert.Equal("offboarding", standard.GetProperty("kind").GetString());
        Assert.Equal(3, standard.GetProperty("tasks").GetArrayLength());
        Assert.Equal("asset_return", standard.GetProperty("tasks")[0].GetProperty("code").GetString());
        Assert.Equal(-2, standard.GetProperty("tasks")[1].GetProperty("due_after_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, standard.GetProperty("tasks")[2].GetProperty("due_after_days").ValueKind);
        Assert.False(standard.GetProperty("tasks")[2].TryGetProperty("code", out _));

        using var empty = await owner.PostAsJsonAsync(Templates, new { });
        using var noTasks = await owner.PostAsJsonAsync(Templates, new { name = "No tasks", tasks = Array.Empty<object>() });
        using var duplicate = await owner.PostAsJsonAsync(Templates, new { name = "Office starter", tasks = new[] { new { title = "Again" } } });
        using var badTask = await owner.PostAsJsonAsync(Templates, new { name = new string('n', 121), tasks = new object[] { new { title = (string?)null }, new { title = "Odd", code = "bake", due_after_days = 400 }, new { title = "Early", due_after_days = -91 } } });
        using var wrongTypes = await owner.PostAsJsonAsync(Templates, new { name = 7, tasks = new object[] { new { title = 3, due_after_days = "soon" } } });
        using var notArray = await owner.PostAsJsonAsync(Templates, new { name = "Not an array", tasks = "none" });
        using var tooMany = await owner.PostAsJsonAsync(Templates, new { name = "Too many", tasks = Enumerable.Range(0, 201).Select(x => new { title = string.Create(CultureInfo.InvariantCulture, $"Task {x}") }).ToArray() });
        using var denied = await reader.PostAsJsonAsync(Templates, new { name = "Denied", tasks = new[] { new { title = "Nope" } } });
        var emptyErrors = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyErrors.HasError("name"));
        Assert.True(emptyErrors.HasError("tasks"));
        Assert.True((await noTasks.ReadJsonAsync()).HasError("tasks"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("name"));
        var taskErrors = await badTask.ReadJsonAsync();
        foreach (var key in new[] { "name", "tasks.0.title", "tasks.1.code", "tasks.1.due_after_days", "tasks.2.due_after_days" })
        {
            Assert.True(taskErrors.HasError(key), key);
        }

        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "name", "tasks.0.title", "tasks.0.due_after_days" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.True((await notArray.ReadJsonAsync()).HasError("tasks"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("tasks"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var listed = await owner.GetAtAsync(Templates);
        using var deniedList = await reader.GetAtAsync(Templates);
        Assert.Equal(["Standard exit"], (await listed.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        var second = await owner.CreateAsync(Templates, new { name = "Contractor exit", tasks = new[] { new { title = "Close the contract", code = "final_settlement" } } });
        using var renamed = await owner.PutAsJsonAsync($"{Templates}/{standard.Id()}", new { name = "Standard leaver" });
        using var sameName = await owner.PutAsJsonAsync($"{Templates}/{standard.Id()}", new { name = "Standard leaver", tasks = new[] { new { title = "Exit interview", code = "exit_interview", due_after_days = 5 } } });
        var changed = (await sameName.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Standard leaver", (await renamed.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, sameName.StatusCode);
        Assert.Equal(1, changed.GetProperty("tasks").GetArrayLength());
        Assert.Equal("exit_interview", changed.GetProperty("tasks")[0].GetProperty("code").GetString());

        using var taken = await owner.PutAsJsonAsync($"{Templates}/{second.Id()}", new { name = "Standard leaver" });
        using var takenByOnboarding = await owner.PutAsJsonAsync($"{Templates}/{second.Id()}", new { name = "Office starter" });
        using var invalid = await owner.PutAsJsonAsync($"{Templates}/{second.Id()}", new { name = (string?)null, tasks = (object?)null });
        using var emptyTasks = await owner.PutAsJsonAsync($"{Templates}/{second.Id()}", new { tasks = Array.Empty<object>() });
        using var badCode = await owner.PutAsJsonAsync($"{Templates}/{second.Id()}", new { tasks = new[] { new { title = "X", code = "bake" } } });
        using var untouched = await owner.PutAsJsonAsync($"{Templates}/{second.Id()}", new { });
        using var unknown = await owner.PutAsJsonAsync($"{Templates}/{Guid.NewGuid()}", new { name = "Nobody" });
        using var onboardingTarget = await owner.PutAsJsonAsync($"{Templates}/{onboarding.Id()}", new { name = "Hijacked" });
        using var deniedChange = await reader.PutAsJsonAsync($"{Templates}/{second.Id()}", new { name = "Denied" });
        Assert.True((await taken.ReadJsonAsync()).HasError("name"));
        Assert.True((await takenByOnboarding.ReadJsonAsync()).HasError("name"));
        var invalidErrors = await invalid.ReadJsonAsync();
        Assert.True(invalidErrors.HasError("name"));
        Assert.True(invalidErrors.HasError("tasks"));
        Assert.True((await emptyTasks.ReadJsonAsync()).HasError("tasks"));
        Assert.True((await badCode.ReadJsonAsync()).HasError("tasks.0.code"));
        Assert.Equal("Contractor exit", (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, onboardingTarget.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedChange.StatusCode);

        using var deniedDelete = await reader.DeleteAtAsync($"{Templates}/{second.Id()}");
        using var onboardingDelete = await owner.DeleteAtAsync($"{Templates}/{onboarding.Id()}");
        using var deleted = await owner.DeleteAtAsync($"{Templates}/{second.Id()}");
        using var deletedAgain = await owner.DeleteAtAsync($"{Templates}/{second.Id()}");
        using var after = await owner.GetAtAsync(Templates);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, onboardingDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(["Standard leaver"], (await after.ReadJsonAsync()).Strings("name"));
    }
}
