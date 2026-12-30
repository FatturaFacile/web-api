// <copyright file="HumanResourcesOffboardingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Offboarding;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the offboarding checklists and the exit interviews: reasons, assets, task planning and views.</summary>
public sealed class HumanResourcesOffboardingRulesTests
{
    /// <summary>Every reason is listed and only the resignations are voluntary.</summary>
    [Fact]
    public void ExitReasons_AreListed_AndOnlyResignationsAreVoluntary()
    {
        Assert.Equal(10, ExitReasonCodes.All.Count);
        Assert.Equal(["resignation_better_offer", "resignation_career_change", "resignation_relocation", "resignation_personal"], ExitReasonCodes.All.Where(ExitReasonCodes.IsVoluntary));
        Assert.False(ExitReasonCodes.IsVoluntary(ExitReasonCodes.Retirement));
        Assert.False(ExitReasonCodes.IsVoluntary("unknown"));
    }

    /// <summary>The reasons are served with their voluntary flag, in order.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReasonCodes_AreServedInOrder()
    {
        var codes = await new ListExitReasonCodesQueryHandler().Handle(new ListExitReasonCodesQuery(), CancellationToken.None);
        Assert.Equal(ExitReasonCodes.All, codes.Select(x => x.Code));
        Assert.True(codes[0].Voluntary);
        Assert.False(codes[^1].Voluntary);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListExitReasonCodesQueryHandler().Handle(null!, CancellationToken.None));
    }

    /// <summary>The assets are read from the equipment kept in the metadata of the employee, whatever their shape.</summary>
    [Fact]
    public void Assets_AreReadFromTheMetadata()
    {
        Assert.Empty(OffboardingAssets.NamesOf(null));
        Assert.Empty(OffboardingAssets.NamesOf("  "));
        Assert.Empty(OffboardingAssets.NamesOf("{not json"));
        Assert.Empty(OffboardingAssets.NamesOf("[1,2]"));
        Assert.Empty(OffboardingAssets.NamesOf(/*lang=json,strict*/ "{\"other\":1}"));
        Assert.Empty(OffboardingAssets.NamesOf(/*lang=json,strict*/ "{\"equipment_assigned\":\"laptop\"}"));
        var names = OffboardingAssets.NamesOf(
            /*lang=json,strict*/ "{\"equipment_assigned\":[\" Laptop \",\"\",7,{\"name\":\"Phone\"},{\"description\":\"Badge\"},{\"type\":\"Key\"},{\"name\":\" \",\"asset_tag\":\"TAG-1\"},{\"name\":5},{}]}");
        Assert.Equal(["Laptop", "Phone", "Badge", "Key", "TAG-1"], names);
    }

    /// <summary>Without a template the default tasks are planned and each asset gets a return task.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Planner_PlansTheDefaultTasks_WithOneReturnPerAsset()
    {
        var planner = new OffboardingTaskPlanner(Translator(translate: false));
        var plain = await planner.PlanAsync(null, [], CancellationToken.None);
        Assert.Equal(["Revoke access to systems and premises", "Hold the exit interview", "Final settlement of salary, leave and expenses"], plain.Select(x => x.Title));
        Assert.Equal([OffboardingTaskCodes.AccessRevocation, OffboardingTaskCodes.ExitInterview, OffboardingTaskCodes.FinalSettlement], plain.Select(x => x.Code));
        Assert.Equal([0, -3, 5], plain.Select(x => x.DueAfterDays));

        var withAssets = await planner.PlanAsync(null, ["Laptop", "Badge"], CancellationToken.None);
        Assert.Equal(5, withAssets.Count);
        Assert.Equal(["Return asset: Laptop", "Return asset: Badge"], withAssets.Take(2).Select(x => x.Title));
        Assert.All(withAssets.Take(2), x => Assert.Equal(OffboardingTaskCodes.AssetReturn, x.Code));
        await Assert.ThrowsAsync<ArgumentNullException>(() => planner.PlanAsync(null, null!, CancellationToken.None));
    }

    /// <summary>The titles come from the translator when it knows the keys.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Planner_UsesTheTranslatedTitles()
    {
        var planner = new OffboardingTaskPlanner(Translator(translate: true));
        var plan = await planner.PlanAsync(null, ["Laptop"], CancellationToken.None);
        Assert.Equal("hr.offboarding.task_asset_return|Laptop", plan[0].Title);
        Assert.Equal("hr.offboarding.task_access_revocation|", plan[1].Title);
    }

    /// <summary>A template is followed as written: unknown codes become custom tasks, a missing delay is zero.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Planner_FollowsTheTemplate()
    {
        var template = new OnboardingTemplate
        {
            Kind = OnboardingKinds.Offboarding,
            Tasks = OnboardingTemplateTasks.Write(
            [
                new("Close the accounts", 2, "bake"),
                new("Return the equipment", null, OffboardingTaskCodes.AssetReturn),
                new("Say goodbye", null),
                new("Hold the interview", -5, OffboardingTaskCodes.ExitInterview),
            ]),
        };
        var planner = new OffboardingTaskPlanner(Translator(translate: false));
        var plan = await planner.PlanAsync(template, ["Laptop"], CancellationToken.None);
        Assert.Equal(["Close the accounts", "Return asset: Laptop", "Say goodbye", "Hold the interview"], plan.Select(x => x.Title));
        Assert.Equal([OffboardingTaskCodes.Custom, OffboardingTaskCodes.AssetReturn, OffboardingTaskCodes.Custom, OffboardingTaskCodes.ExitInterview], plan.Select(x => x.Code));
        Assert.Equal([2, 0, 0, -5], plan.Select(x => x.DueAfterDays));

        var noAssets = await planner.PlanAsync(template, [], CancellationToken.None);
        Assert.Equal(3, noAssets.Count);
    }

    /// <summary>The views show the records with their codes, tasks and employee, and read the feedback in the clear.</summary>
    [Fact]
    public void Views_ShowTheRecords()
    {
        var department = Guid.NewGuid();
        var employee = new Employee { EmployeeNumber = "E-1", FullName = "Ada Rossi", DepartmentId = department, TerminationDate = new DateOnly(2027, 3, 1) };
        var shown = OffboardingViews.EmployeeOf(employee);
        Assert.Equal("E-1", shown.EmployeeNumber);
        Assert.Equal(department, shown.DepartmentId);
        Assert.Equal(new DateOnly(2027, 3, 1), shown.TerminationDate);

        var checklist = new OnboardingChecklist { Kind = OnboardingKinds.Offboarding, EmployeeId = employee.Id, ReferenceDate = new DateOnly(2027, 3, 1) };
        var tasks = new[]
        {
            new OnboardingTask { OnboardingChecklistId = checklist.Id, Title = "Exit", Code = OffboardingTaskCodes.ExitInterview, DueOn = new DateOnly(2027, 2, 26), SortOrder = 1 },
            new OnboardingTask { OnboardingChecklistId = checklist.Id, Title = "Keys", SortOrder = 2, CompletedAt = DateTime.UtcNow },
        };
        var view = OffboardingViews.ChecklistOf(checklist, tasks, shown);
        Assert.Equal(2, view.Tasks.Count);
        Assert.Equal(OffboardingTaskCodes.ExitInterview, view.Tasks[0].Code);
        Assert.Null(view.Tasks[1].Code);
        Assert.Equal(shown, view.Employee);
        Assert.Null(OffboardingViews.ChecklistOf(checklist, [], null).Employee);

        var protector = new Mock<ISecretProtector>();
        _ = protector.Setup(x => x.Unprotect(It.IsAny<string>())).Returns<string>(x => "clear:" + x);
        var interview = new ExitInterview { EmployeeId = employee.Id, ReasonCode = ExitReasonCodes.Retirement, ConductedOn = new DateOnly(2027, 2, 20), Feedback = "sealed", SatisfactionRating = 4, WouldRecommend = true, EligibleForRehire = false };
        var shownInterview = OffboardingViews.InterviewOf(interview, shown, protector.Object);
        Assert.Equal("clear:sealed", shownInterview.Feedback);
        Assert.Equal(4, shownInterview.SatisfactionRating);
        Assert.True(shownInterview.WouldRecommend);
        Assert.False(shownInterview.EligibleForRehire);
        Assert.Null(OffboardingViews.InterviewOf(new ExitInterview(), null, protector.Object).Feedback);

        Assert.Throws<ArgumentNullException>(() => OffboardingViews.EmployeeOf(null!));
        Assert.Throws<ArgumentNullException>(() => OffboardingViews.TaskOf(null!));
        Assert.Throws<ArgumentNullException>(() => OffboardingViews.ChecklistOf(null!, [], null));
        Assert.Throws<ArgumentNullException>(() => OffboardingViews.ChecklistOf(checklist, null!, null));
        Assert.Throws<ArgumentNullException>(() => OffboardingViews.InterviewOf(null!, null, protector.Object));
        Assert.Throws<ArgumentNullException>(() => OffboardingViews.InterviewOf(interview, null, null!));
    }

    /// <summary>The errors carry the codes and fields the problem details are built from.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("hr_offboarding_checklist_not_found", OffboardingErrors.ChecklistNotFound().Code);
        Assert.Equal("employee_id", OffboardingErrors.EmployeeNotLeaving().Field);
        Assert.Equal("employee_id", OffboardingErrors.AlreadyStarted().Field);
        Assert.Equal("id", OffboardingErrors.NotOffboardingTask().Field);
    }

    private static ITranslator Translator(bool translate)
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(x => x.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .Returns<string, LocaleCode?, IReadOnlyDictionary<string, object?>?, CancellationToken>((key, _, parameters, _) =>
                Task.FromResult(translate ? key + "|" + AssetOf(parameters) : null));
        return translator.Object;
    }

    private static string AssetOf(IReadOnlyDictionary<string, object?>? parameters) =>
        parameters is null ? string.Empty : (string)parameters["asset"]!;
}
