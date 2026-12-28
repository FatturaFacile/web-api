// <copyright file="HumanResourcesOffboardingChecklistsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The offboarding checklists over HTTP: start, validation, listing, showing and completing the tasks.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesOffboardingChecklistsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Checklists = Hr + "/offboarding-checklists";
    private const string Templates = Hr + "/offboarding-templates";
    private const string Tasks = Hr + "/offboarding-tasks";

    /// <summary>Checklists are started from the default tasks or a template, validated, listed, shown and completed task by task.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Checklists_AreStarted_Validated_Listed_Shown_AndCompleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOffboardingChecklists");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedAsync(world.Tenant);

        using var empty = await owner.PostAsJsonAsync(Checklists, new { });
        using var unknown = await owner.PostAsJsonAsync(Checklists, new { employee_id = Guid.NewGuid(), template_id = Guid.NewGuid() });
        using var stillWorking = await owner.PostAsJsonAsync(Checklists, new { employee_id = staff.Active });
        using var wrongTypes = await owner.PostAsJsonAsync(Checklists, new { employee_id = "nobody", template_id = 5 });
        using var denied = await reader.PostAsJsonAsync(Checklists, new { employee_id = staff.WithAssets });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("employee_id"));
        var unknownErrors = await unknown.ReadJsonAsync();
        Assert.True(unknownErrors.HasError("employee_id"));
        Assert.True(unknownErrors.HasError("template_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stillWorking.StatusCode);
        Assert.True((await stillWorking.ReadJsonAsync()).HasError("employee_id"));
        var typeErrors = await wrongTypes.ReadJsonAsync();
        Assert.True(typeErrors.HasError("employee_id"));
        Assert.True(typeErrors.HasError("template_id"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var first = await owner.CreateAsync(Checklists, new { employee_id = staff.WithAssets });
        Assert.Equal("offboarding", first.GetProperty("kind").GetString());
        Assert.Equal("2027-03-01", first.GetProperty("reference_date").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("onboarding_template_id").ValueKind);
        Assert.Equal("OB-1", first.GetProperty("employee").GetProperty("employee_number").GetString());
        var firstTasks = first.GetProperty("tasks");
        Assert.Equal(5, firstTasks.GetArrayLength());
        Assert.Contains("Laptop", firstTasks[0].GetProperty("title").GetString(), StringComparison.Ordinal);
        Assert.Contains("Badge", firstTasks[1].GetProperty("title").GetString(), StringComparison.Ordinal);
        Assert.Equal(["asset_return", "asset_return", "access_revocation", "exit_interview", "final_settlement"], firstTasks.EnumerateArray().Select(x => x.GetProperty("code").GetString()));
        Assert.Equal(["2027-03-01", "2027-03-01", "2027-03-01", "2027-02-26", "2027-03-06"], firstTasks.EnumerateArray().Select(x => x.GetProperty("due_on").GetString()));
        Assert.Equal([0, 1, 2, 3, 4], firstTasks.EnumerateArray().Select(x => x.GetProperty("sort_order").GetInt32()));
        Assert.All(firstTasks.EnumerateArray(), x => Assert.Equal(JsonValueKind.Null, x.GetProperty("completed_at").ValueKind));

        using var again = await owner.PostAsJsonAsync(Checklists, new { employee_id = staff.WithAssets });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("employee_id"));

        var onboardingTemplate = await owner.CreateAsync($"{Hr}/onboarding-templates", new { name = "Office starter", tasks = new[] { new { title = "Laptop", due_after_days = 1 } } });
        var template = await owner.CreateAsync(Templates, new
        {
            name = "Leaver standard",
            tasks = new object[] { new { title = "Disable the account", code = "access_revocation", due_after_days = 2 }, new { title = "Free text" } },
        });
        using var wrongKind = await owner.PostAsJsonAsync(Checklists, new { employee_id = staff.Plain, template_id = onboardingTemplate.Id() });
        Assert.Equal(HttpStatusCode.NotFound, wrongKind.StatusCode);

        var second = await owner.CreateAsync(Checklists, new { employee_id = staff.Plain, template_id = template.Id() });
        Assert.Equal(template.Id(), second.GetProperty("onboarding_template_id").GetString());
        Assert.Equal(["Disable the account", "Free text"], second.GetProperty("tasks").EnumerateArray().Select(x => x.GetProperty("title").GetString()));
        Assert.Equal(["access_revocation", "custom"], second.GetProperty("tasks").EnumerateArray().Select(x => x.GetProperty("code").GetString()));
        Assert.Equal(["2027-03-03", "2027-03-01"], second.GetProperty("tasks").EnumerateArray().Select(x => x.GetProperty("due_on").GetString()));

        var third = await owner.CreateAsync(Checklists, new { employee_id = staff.Undated });
        Assert.Equal(template.Id(), third.GetProperty("onboarding_template_id").GetString());
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), third.GetProperty("reference_date").GetString());

        using var listed = await owner.GetAtAsync(Checklists);
        using var ofFirst = await owner.GetAtAsync($"{Checklists}?employee_id={staff.WithAssets}");
        using var open = await owner.GetAtAsync($"{Checklists}?status=open");
        using var completed = await owner.GetAtAsync($"{Checklists}?status=completed");
        using var badFilter = await owner.GetAtAsync($"{Checklists}?employee_id=xyz");
        using var deniedList = await reader.GetAtAsync(Checklists);
        var listedBody = await listed.ReadJsonAsync();
        Assert.Equal([staff.Undated.ToString(), staff.Plain.ToString(), staff.WithAssets.ToString()], listedBody.Strings("employee_id"));
        Assert.Equal(5, listedBody.GetProperty("data")[2].GetProperty("tasks").GetArrayLength());
        Assert.Equal("OB-3", listedBody.GetProperty("data")[0].GetProperty("employee").GetProperty("employee_number").GetString());
        Assert.Equal([staff.WithAssets.ToString()], (await ofFirst.ReadJsonAsync()).Strings("employee_id"));
        Assert.Equal(3, (await open.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await completed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.True((await badFilter.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        using var shown = await owner.GetAtAsync($"{Checklists}/{first.Id()}");
        using var missing = await owner.GetAtAsync($"{Checklists}/{Guid.NewGuid()}");
        using var onboardingShown = await owner.GetAtAsync($"{Checklists}/{staff.OnboardingChecklist}");
        using var deniedShow = await reader.GetAtAsync($"{Checklists}/{first.Id()}");
        Assert.Equal(5, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("tasks").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, onboardingShown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);

        var secondTasks = second.GetProperty("tasks");
        using var done = await owner.PostAsJsonAsync($"{Tasks}/{secondTasks[0].Id()}/complete", new { });
        var doneBody = (await done.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, doneBody.GetProperty("completed_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, doneBody.GetProperty("completed_by").ValueKind);
        using var doneAgain = await owner.PostAsJsonAsync($"{Tasks}/{secondTasks[0].Id()}/complete", new { });
        Assert.Equal(doneBody.GetProperty("completed_at").GetString(), (await doneAgain.ReadJsonAsync()).GetProperty("data").GetProperty("completed_at").GetString());
        using var stillOpen = await owner.GetAtAsync($"{Checklists}/{second.Id()}");
        Assert.Equal(JsonValueKind.Null, (await stillOpen.ReadJsonAsync()).GetProperty("data").GetProperty("completed_at").ValueKind);

        using var last = await owner.PostAsJsonAsync($"{Tasks}/{secondTasks[1].Id()}/complete", new { });
        using var closed = await owner.GetAtAsync($"{Checklists}/{second.Id()}");
        using var completedNow = await owner.GetAtAsync($"{Checklists}?status=completed");
        using var openNow = await owner.GetAtAsync($"{Checklists}?status=open");
        Assert.Equal(HttpStatusCode.OK, last.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("completed_at").ValueKind);
        Assert.Equal([staff.Plain.ToString()], (await completedNow.ReadJsonAsync()).Strings("employee_id"));
        Assert.Equal(2, (await openNow.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var unknownTask = await owner.PostAsJsonAsync($"{Tasks}/{Guid.NewGuid()}/complete", new { });
        using var onboardingTask = await owner.PostAsJsonAsync($"{Tasks}/{staff.OnboardingTask}/complete", new { });
        using var deniedTask = await reader.PostAsJsonAsync($"{Tasks}/{secondTasks[0].Id()}/complete", new { });
        Assert.Equal(HttpStatusCode.NotFound, unknownTask.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onboardingTask.StatusCode);
        Assert.True((await onboardingTask.ReadJsonAsync()).HasError("id"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedTask.StatusCode);
    }

    private static Employee Leaver(string number, DateOnly? left, string? metadata) => new()
    {
        EmployeeNumber = number,
        FirstName = number,
        LastName = "Leaver",
        FullName = number + " Leaver",
        WorkEmail = number.ToLowerInvariant() + "@example.test",
        HireDate = new DateOnly(2020, 1, 1),
        EmploymentStatus = EmploymentStatuses.Terminated,
        TerminationDate = left,
        Metadata = metadata,
    };

    private Task<Staff> SeedAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var withAssets = Leaver("OB-1", new DateOnly(2027, 3, 1), /*lang=json,strict*/ "{\"equipment_assigned\":[\"Laptop\",{\"name\":\"Badge\"}]}");
            var plain = Leaver("OB-2", new DateOnly(2027, 3, 1), null);
            var undated = Leaver("OB-3", null, null);
            var active = new Employee { EmployeeNumber = "OB-4", FirstName = "Ada", LastName = "Active", FullName = "Ada Active", WorkEmail = "ob-4@example.test", HireDate = new DateOnly(2020, 1, 1), EmploymentStatus = EmploymentStatuses.Active };
            foreach (var employee in new[] { withAssets, plain, undated, active })
            {
                employee.AssignTenant(tenant);
            }

            var onboarding = new OnboardingChecklist { EmployeeId = active.Id, Kind = OnboardingKinds.Onboarding };
            onboarding.AssignTenant(tenant);
            var onboardingTask = new OnboardingTask { OnboardingChecklistId = onboarding.Id, Title = "Laptop" };
            onboardingTask.AssignTenant(tenant);
            db.AddRange(withAssets, plain, undated, active, onboarding, onboardingTask);
            await db.SaveChangesAsync();
            return new Staff(withAssets.Id, plain.Id, undated.Id, active.Id, onboarding.Id, onboardingTask.Id);
        });

    private sealed record Staff(Guid WithAssets, Guid Plain, Guid Undated, Guid Active, Guid OnboardingChecklist, Guid OnboardingTask);
}
