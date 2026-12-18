// <copyright file="RpWindowRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ResourceCapacity;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.ResourceCapacity;

/// <summary>The planning window shared by the planning views.</summary>
public sealed class RpWindowRulesTests
{
    /// <summary>An empty window is valid and falls back to the defaults.</summary>
    [Fact]
    public void EmptyWindow_IsValid()
    {
        var failures = Check(new RpWindow(), limitSpan: true);
        var window = new RpWindow();

        Assert.Empty(failures);
        Assert.Equal(new DateOnly(2026, 1, 1), window.FromOr(new DateOnly(2026, 1, 1)));
        Assert.Equal(new DateOnly(2026, 2, 1), window.ToOr(new DateOnly(2026, 2, 1)));
        Assert.Null(window.Employees());
    }

    /// <summary>A complete valid window is read as sent.</summary>
    [Fact]
    public void FullWindow_IsRead()
    {
        var employee = Guid.NewGuid();
        var window = new RpWindow
        {
            From = "2026-01-05",
            To = "2026-03-01",
            Granularity = "day",
            GroupBy = "cost_center",
            DepartmentId = Guid.NewGuid().ToString(),
            EmployeeIds = [employee.ToString(), "nonsense"],
            ProjectId = Guid.NewGuid().ToString(),
            BookingType = "HardCommitted",
            SkillId = Guid.NewGuid().ToString(),
            Category = "c",
            Country = "CH",
            Region = "TI",
            Municipality = "Lugano",
            Year = "2026",
        };

        Assert.Equal(new DateOnly(2026, 1, 5), window.FromOr(default));
        Assert.Equal(new DateOnly(2026, 3, 1), window.ToOr(default));
        Assert.Equal<Guid>([employee], window.Employees());
        Assert.Single(Check(window, limitSpan: true));
    }

    /// <summary>Every rule of the window reports its field.</summary>
    [Fact]
    public void Rules_ReportTheirFields()
    {
        var window = new RpWindow
        {
            From = "05/01/2026",
            To = "nonsense",
            Granularity = "month",
            GroupBy = "team",
            DepartmentId = "x",
            EmployeeIds = ["y"],
            ProjectId = "z",
            BookingType = "Other",
            SkillId = "w",
            Category = new string('c', 61),
            Country = "CHE",
            Region = new string('r', 11),
            Municipality = new string('m', 121),
            Year = "1999",
        };

        var fields = Check(window, limitSpan: true).ConvertAll(f => f.PropertyName);

        foreach (var field in new[] { "from", "to", "granularity", "group_by", "department_id", "employee_id.0", "project_id", "booking_type", "skill_id", "category", "country", "region", "municipality", "year" })
        {
            Assert.Contains(field, fields);
        }
    }

    /// <summary>The end must not precede the start, and a computed view caps the span.</summary>
    [Fact]
    public void Period_IsOrdered_AndCapped()
    {
        var backwards = new RpWindow { From = "2026-03-01", To = "2026-01-01" };
        var huge = new RpWindow { From = "2020-01-01", To = "2030-01-01" };

        Assert.Single(Check(backwards, limitSpan: false));
        Assert.Single(Check(huge, limitSpan: true));
        Assert.Empty(Check(huge, limitSpan: false));
        Assert.Equal(new DateOnly(2026, 2, 28), RpWindow.Date("2026-02-28"));
        Assert.Null(RpWindow.Date("2026-02-30"));
        Assert.Null(RpWindow.Date(null));
    }

    /// <summary>The year must be a number between 2000 and 2100.</summary>
    [Fact]
    public void Year_MustBeInRange()
    {
        Assert.Empty(Check(new RpWindow { Year = "2100" }, limitSpan: true));
        Assert.Single(Check(new RpWindow { Year = "2101" }, limitSpan: true));
        Assert.Single(Check(new RpWindow { Year = "abc" }, limitSpan: true));
    }

    private static List<ValidationFailure> Check(RpWindow window, bool limitSpan)
    {
        var failures = new List<ValidationFailure>();
        RpWindowRules.Check(failures, window, limitSpan);
        return failures;
    }
}
