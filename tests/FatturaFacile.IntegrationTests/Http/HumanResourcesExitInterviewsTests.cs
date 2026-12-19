// <copyright file="HumanResourcesExitInterviewsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The exit reasons and the exit interviews over HTTP: validation, recording, replacing, linking to the checklist and listing.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesExitInterviewsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Interviews = Hr + "/exit-interviews";
    private const string Checklists = Hr + "/offboarding-checklists";

    /// <summary>The reasons for leaving are listed in order, the resignations marked voluntary.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReasonCodes_AreListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrExitReasons");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var listed = await owner.GetAtAsync($"{Hr}/exit-reason-codes");
        using var denied = await reader.GetAtAsync($"{Hr}/exit-reason-codes");
        var data = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(10, data.GetArrayLength());
        Assert.Equal("resignation_better_offer", data[0].GetProperty("code").GetString());
        Assert.True(data[0].GetProperty("voluntary").GetBoolean());
        Assert.Equal("other", data[9].GetProperty("code").GetString());
        Assert.False(data[9].GetProperty("voluntary").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>Interviews are validated, recorded once per employee, linked to the open checklist and listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Interviews_AreValidated_Recorded_Replaced_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrExitInterviews");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var staff = await SeedAsync(world.Tenant);

        using var empty = await owner.PostAsJsonAsync(Interviews, new { });
        using var invalid = await owner.PostAsJsonAsync(Interviews, new { employee_id = staff.First, conducted_on = "2027-02-20", reason_code = "bored", satisfaction_rating = 6, feedback = new string('f', 10_001) });
        using var tooLow = await owner.PostAsJsonAsync(Interviews, new { employee_id = staff.First, conducted_on = "2027-02-20", reason_code = "other", satisfaction_rating = 0 });
        using var unknown = await owner.PostAsJsonAsync(Interviews, new { employee_id = Guid.NewGuid(), interviewer_employee_id = Guid.NewGuid(), conducted_on = "2027-02-20", reason_code = "other" });
        using var wrongTypes = await owner.PostAsJsonAsync(Interviews, new { employee_id = "nobody", conducted_on = "yesterday", reason_code = 5, would_recommend = "maybe", eligible_for_rehire = "perhaps", satisfaction_rating = "high", feedback = 7 });
        using var stillWorking = await owner.PostAsJsonAsync(Interviews, new { employee_id = staff.Active, conducted_on = "2027-02-20", reason_code = "other" });
        using var denied = await reader.PostAsJsonAsync(Interviews, new { employee_id = staff.First, conducted_on = "2027-02-20", reason_code = "other" });
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "conducted_on", "reason_code" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "reason_code", "satisfaction_rating", "feedback" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.True((await tooLow.ReadJsonAsync()).HasError("satisfaction_rating"));
        var unknownErrors = await unknown.ReadJsonAsync();
        Assert.True(unknownErrors.HasError("employee_id"));
        Assert.True(unknownErrors.HasError("interviewer_employee_id"));
        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "conducted_on", "reason_code", "would_recommend", "eligible_for_rehire", "satisfaction_rating", "feedback" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, stillWorking.StatusCode);
        Assert.True((await stillWorking.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var checklist = await owner.CreateAsync(Checklists, new { employee_id = staff.First });
        var firstInterview = await owner.CreateAsync(Interviews, new
        {
            employee_id = staff.First,
            interviewer_employee_id = staff.Active,
            conducted_on = "2027-02-20",
            reason_code = "resignation_better_offer",
            would_recommend = true,
            eligible_for_rehire = false,
            satisfaction_rating = 4,
            feedback = "Great place",
        });
        Assert.Equal(checklist.Id(), firstInterview.GetProperty("onboarding_checklist_id").GetString());
        Assert.Equal("Great place", firstInterview.GetProperty("feedback").GetString());
        Assert.Equal(staff.Active.ToString(), firstInterview.GetProperty("interviewer_employee_id").GetString());
        Assert.Equal("2027-02-20", firstInterview.GetProperty("conducted_on").GetString());
        Assert.True(firstInterview.GetProperty("would_recommend").GetBoolean());
        Assert.False(firstInterview.GetProperty("eligible_for_rehire").GetBoolean());
        Assert.Equal("OB-1", firstInterview.GetProperty("employee").GetProperty("employee_number").GetString());
        var stored = await StoredAsync(staff.First);
        Assert.Single(stored);
        Assert.NotNull(stored[0].Feedback);
        Assert.NotEqual("Great place", stored[0].Feedback);

        using var shown = await owner.GetAtAsync($"{Checklists}/{checklist.Id()}");
        var shownBody = (await shown.ReadJsonAsync()).GetProperty("data");
        var interviewTask = shownBody.GetProperty("tasks").EnumerateArray().Single(x => string.Equals(x.GetProperty("code").GetString(), "exit_interview", StringComparison.Ordinal));
        Assert.NotEqual(JsonValueKind.Null, interviewTask.GetProperty("completed_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, shownBody.GetProperty("completed_at").ValueKind);

        var replaced = await owner.CreateAsync(Interviews, new { employee_id = staff.First, conducted_on = "2027-02-21", reason_code = "retirement", feedback = (string?)null });
        Assert.Equal(firstInterview.Id(), replaced.Id());
        Assert.Equal("retirement", replaced.GetProperty("reason_code").GetString());
        Assert.Equal(JsonValueKind.Null, replaced.GetProperty("feedback").ValueKind);
        Assert.Equal(4, replaced.GetProperty("satisfaction_rating").GetInt32());
        Assert.True(replaced.GetProperty("would_recommend").GetBoolean());
        Assert.Single(await StoredAsync(staff.First));

        var plain = await owner.CreateAsync(Interviews, new { employee_id = staff.Second, conducted_on = "2027-02-10", reason_code = "contract_end", feedback = "Plain" });
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("onboarding_checklist_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("satisfaction_rating").ValueKind);

        var interviewOnly = await owner.CreateAsync($"{Hr}/offboarding-templates", new { name = "Interview only", tasks = new[] { new { title = "Interview", code = "exit_interview" } } });
        var closing = await owner.CreateAsync(Checklists, new { employee_id = staff.Third, template_id = interviewOnly.Id() });
        _ = await owner.CreateAsync(Interviews, new { employee_id = staff.Third, conducted_on = "2027-02-05", reason_code = "mutual_agreement" });
        using var closed = await owner.GetAtAsync($"{Checklists}/{closing.Id()}");
        Assert.NotEqual(JsonValueKind.Null, (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("completed_at").ValueKind);

        using var listed = await owner.GetAtAsync(Interviews);
        using var ofSecond = await owner.GetAtAsync($"{Interviews}?employee_id={staff.Second}");
        using var retired = await owner.GetAtAsync($"{Interviews}?reason_code=retirement");
        using var badFilter = await owner.GetAtAsync($"{Interviews}?employee_id=xyz");
        using var deniedList = await reader.GetAtAsync(Interviews);
        var listedBody = await listed.ReadJsonAsync();
        Assert.Equal(["2027-02-21", "2027-02-10", "2027-02-05"], listedBody.Strings("conducted_on"));
        Assert.Equal("Plain", listedBody.GetProperty("data")[1].GetProperty("feedback").GetString());
        Assert.Equal("OB-2", listedBody.GetProperty("data")[1].GetProperty("employee").GetProperty("employee_number").GetString());
        Assert.Equal(["contract_end"], (await ofSecond.ReadJsonAsync()).Strings("reason_code"));
        Assert.Equal([staff.First.ToString()], (await retired.ReadJsonAsync()).Strings("employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.True((await badFilter.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    private static Employee Person(string number, string status) => new()
    {
        EmployeeNumber = number,
        FirstName = number,
        LastName = "Person",
        FullName = number + " Person",
        WorkEmail = number.ToLowerInvariant() + "@example.test",
        HireDate = new DateOnly(2020, 1, 1),
        EmploymentStatus = status,
        TerminationDate = string.Equals(status, EmploymentStatuses.Terminated, StringComparison.Ordinal) ? new DateOnly(2027, 3, 1) : null,
    };

    private Task<IReadOnlyList<ExitInterview>> StoredAsync(Guid employee) =>
        factory.InGlobalScopeAsync(async db => (IReadOnlyList<ExitInterview>)await db.Set<ExitInterview>().IgnoreQueryFilters().Where(x => x.EmployeeId == employee).ToListAsync());

    private Task<Staff> SeedAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var first = Person("OB-1", EmploymentStatuses.Terminated);
            var second = Person("OB-2", EmploymentStatuses.Terminated);
            var third = Person("OB-3", EmploymentStatuses.Terminated);
            var active = Person("OB-4", EmploymentStatuses.Active);
            foreach (var employee in new[] { first, second, third, active })
            {
                employee.AssignTenant(tenant);
            }

            db.AddRange(first, second, third, active);
            await db.SaveChangesAsync();
            return new Staff(first.Id, second.Id, third.Id, active.Id);
        });

    private sealed record Staff(Guid First, Guid Second, Guid Third, Guid Active);
}
