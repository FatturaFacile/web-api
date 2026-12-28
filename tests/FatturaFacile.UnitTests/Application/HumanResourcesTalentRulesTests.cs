// <copyright file="HumanResourcesTalentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.HumanResources.Offboarding;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.HumanResources.Talent;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the performance reviews, training, certifications and offboarding templates: numbers, views and field rules.</summary>
public sealed class HumanResourcesTalentRulesTests
{
    /// <summary>The numbers carry a prefix, the day and five characters of a fixed alphabet, and differ from call to call.</summary>
    [Fact]
    public void Numbers_CarryThePrefixTheDayAndARandomSuffix()
    {
        var day = new DateOnly(2027, 3, 9);
        Assert.Matches("^PRV-20270309-[A-Z2-9]{5}$", TalentNumbers.Review(day));
        Assert.Matches("^TRN-20270309-[A-Z2-9]{5}$", TalentNumbers.Enrollment(day));
        Assert.Matches("^CRT-20270309-[A-Z2-9]{5}$", TalentNumbers.Certificate(day));
        Assert.NotEqual(TalentNumbers.Review(day), TalentNumbers.Review(day));
    }

    /// <summary>The current day follows the clock in UTC.</summary>
    [Fact]
    public void Today_FollowsTheClock()
    {
        var clock = new FixedClock(new DateTimeOffset(2027, 12, 31, 23, 30, 0, TimeSpan.Zero));
        Assert.Equal(new DateOnly(2027, 12, 31), TalentDates.Today(clock));
        Assert.Throws<ArgumentNullException>(() => TalentDates.Today(null!));
    }

    /// <summary>The lists of the codes are complete.</summary>
    [Fact]
    public void Codes_AreListed()
    {
        Assert.Equal(4, PerformanceReviewTypes.All.Count);
        Assert.Equal(["ready_now", "ready_1_2_years", "not_ready"], SuccessorReadiness.All);
        Assert.Equal(5, OffboardingTaskCodes.All.Count);
        Assert.Contains(OffboardingTaskCodes.AssetReturn, OffboardingTaskCodes.All);
    }

    /// <summary>A review is shown with its goals and competencies as JSON, or without them when they were never stored.</summary>
    [Fact]
    public void ReviewView_ParsesTheStoredJson()
    {
        var review = new PerformanceReview { ReviewNumber = "PRV-1", Goals = /*lang=json,strict*/ "[{\"title\":\"Ship\"}]", Competencies = " ", ReviewDate = new DateOnly(2027, 1, 1) };
        var view = TalentViews.ReviewOf(review);
        Assert.Equal("Ship", view.Goals!.Value[0].GetProperty("title").GetString());
        Assert.Null(view.Competencies);
        Assert.Equal("PRV-1", view.ReviewNumber);
        Assert.Null(TalentViews.ReviewOf(new PerformanceReview()).Goals);
    }

    /// <summary>The other records are shown with their values.</summary>
    [Fact]
    public void Views_ShowTheRecords()
    {
        var team = TalentViews.TeamOf(new Team { Code = "C", Name = "Core", DepartmentId = Guid.Empty });
        var course = TalentViews.CourseOf(new TrainingCourse { CourseCode = "F1", Title = "Fire", ValidityMonths = 6 });
        var record = TalentViews.RecordOf(new TrainingRecord { EnrollmentNumber = "TRN-1", Score = 90m, Notes = "n" });
        var certification = TalentViews.CertificationOf(new Certification { Code = "CERT-F1", ExpiryDate = new DateOnly(2030, 1, 1) });
        Assert.Equal("Core", team.Name);
        Assert.Equal(6, course.ValidityMonths);
        Assert.Equal(90m, record.Score);
        Assert.Equal(new DateOnly(2030, 1, 1), certification.ExpiryDate);
        Assert.Throws<ArgumentNullException>(() => TalentViews.TeamOf(null!));
        Assert.Throws<ArgumentNullException>(() => TalentViews.ReviewOf(null!));
        Assert.Throws<ArgumentNullException>(() => TalentViews.CourseOf(null!));
        Assert.Throws<ArgumentNullException>(() => TalentViews.RecordOf(null!));
        Assert.Throws<ArgumentNullException>(() => TalentViews.CertificationOf(null!));
    }

    /// <summary>A template task shows its code only when it has one, and the code survives storage.</summary>
    [Fact]
    public void TemplateTasks_KeepTheCodeOnlyWhenSet()
    {
        var json = OnboardingTemplateTasks.Write([new OnboardingTemplateTaskDto("Laptop", 1), new OnboardingTemplateTaskDto("Return", 0, "asset_return")]);
        Assert.DoesNotContain("\"code\":null", json, StringComparison.Ordinal);
        var back = OnboardingTemplateTasks.Read(json);
        Assert.Null(back[0].Code);
        Assert.Equal("asset_return", back[1].Code);
        Assert.Equal(JsonValueKind.String, JsonElement.Parse(json)[1].GetProperty("code").ValueKind);
    }

    /// <summary>The offboarding template rules require the name and the tasks on creation and check the sent values on a change.</summary>
    [Fact]
    public void OffboardingRules_CheckTheTemplate()
    {
        var failures = new List<ValidationFailure>();
        OffboardingValidation.Check(failures, new TestTemplate(), Presence.Required);
        Assert.Equal(["name", "tasks"], failures.Select(x => x.PropertyName));

        failures.Clear();
        OffboardingValidation.Check(failures, new TestTemplate(), Presence.RequiredWhenSent);
        Assert.Empty(failures);

        failures.Clear();
        var tasks = new List<OffboardingTaskInput>
        {
            new(new Optional<string?>("Return"), new Optional<string?>("asset_return"), new Optional<int?>(0)),
            new(new Optional<string?>(null), new Optional<string?>("bake"), new Optional<int?>(999)),
            new(new Optional<string?>("Plain"), default, default),
        };
        OffboardingValidation.Check(failures, new TestTemplate { Name = new Optional<string?>("Exit"), Tasks = new Optional<IReadOnlyList<OffboardingTaskInput>?>(tasks) }, Presence.Required);
        Assert.Equal(["tasks.1.title", "tasks.1.code", "tasks.1.due_after_days"], failures.Select(x => x.PropertyName));

        failures.Clear();
        var many = Enumerable.Range(0, CreateOnboardingTemplateCommandValidator.MaximumTasks + 1)
            .Select(_ => new OffboardingTaskInput(new Optional<string?>("Task"), default, default))
            .ToList();
        OffboardingValidation.Check(failures, new TestTemplate { Tasks = new Optional<IReadOnlyList<OffboardingTaskInput>?>(many) }, Presence.RequiredWhenSent);
        Assert.Equal("tasks", Assert.Single(failures).PropertyName);

        var stored = OffboardingValidation.TasksOf(tasks.Where(x => x.Title.Value is not null).ToList());
        Assert.Equal([("Return", 0, "asset_return"), ("Plain", null, null)], stored.Select(x => (x.Title, x.DueAfterDays, x.Code)));
        Assert.Throws<ArgumentNullException>(() => OffboardingValidation.Check(null!, new TestTemplate(), Presence.Required));
        Assert.Throws<ArgumentNullException>(() => OffboardingValidation.Check([], null!, Presence.Required));
        Assert.Throws<ArgumentNullException>(() => OffboardingValidation.TasksOf(null!));
    }

    /// <summary>The offboarding templates are shown with their tasks.</summary>
    [Fact]
    public void TemplateView_ShowsTheTasks()
    {
        var template = new OnboardingTemplate { Kind = OnboardingKinds.Offboarding, Name = "Exit", Tasks = /*lang=json,strict*/ "[{\"title\":\"A\",\"due_after_days\":2,\"code\":\"custom\"}]" };
        var view = OffboardingTemplateViews.TemplateOf(template);
        Assert.Equal("Exit", view.Name);
        Assert.Equal("custom", Assert.Single(view.Tasks).Code);
        Assert.Throws<ArgumentNullException>(() => OffboardingTemplateViews.TemplateOf(null!));
    }

    private sealed record TestTemplate : OffboardingTemplateFields;

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
