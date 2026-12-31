// <copyright file="QualityInspectionRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The sampling plans and control plan rules.</summary>
public sealed class QualityInspectionRulesTests
{
    /// <summary>The sampling plan follows the lot size, AQL and level.</summary>
    /// <param name="lot">The lot size.</param>
    /// <param name="aql">The AQL.</param>
    /// <param name="level">The level.</param>
    /// <param name="letter">The expected code letter.</param>
    /// <param name="size">The expected sample size.</param>
    /// <param name="accept">The expected acceptance number.</param>
    /// <param name="full">Whether the whole lot is expected.</param>
    [Theory]
    [InlineData(1000, "1.0", "II", "J", 80, 2, false)]
    [InlineData(1000, "2.5", "I", "G", 32, 2, false)]
    [InlineData(1000, "0.65", "III", "K", 125, 2, false)]
    [InlineData(100, "0.065", "II", "L", 100, 0, true)]
    // ISO 2859-1: AQL 6.5 reaches 21 acceptances at code letter L, and the larger letters point back up to it
    [InlineData(1_000_000, "6.5", "II", "L", 200, 21, false)]
    public void Plan_FollowsTheStandard(int lot, string aql, string level, string letter, int size, int accept, bool full)
    {
        var plan = AqlSamplingPlan.Plan(lot, decimal.Parse(aql, System.Globalization.CultureInfo.InvariantCulture), level);

        Assert.Equal(letter, plan.CodeLetter);
        Assert.Equal(size, plan.SampleSize);
        Assert.Equal(accept, plan.Accept);
        Assert.Equal(accept + 1, plan.Reject);
        Assert.Equal(full, plan.FullInspection);
    }

    /// <summary>Unsupported values are refused.</summary>
    [Fact]
    public void Plan_RefusesUnsupportedValues()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => AqlSamplingPlan.Plan(0, 1m, "II"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => AqlSamplingPlan.Plan(10, 3m, "II"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => AqlSamplingPlan.Plan(10, 1m, "IV"));
    }

    /// <summary>A creation needs its fields and valid parameters; a change cannot send the code.</summary>
    [Fact]
    public void Rules_CheckTheSentFields()
    {
        var created = new List<ValidationFailure>();
        var changed = new List<ValidationFailure>();
        var line = new ControlPlanParameterLine { Sequence = new Optional<int?>(0) };

        ControlPlanRules.Check(
            created,
            new ControlPlanFields
            {
                Aql = new Optional<decimal?>(3m),
                SamplingEveryN = new Optional<int?>(0),
                Parameters = new Optional<IReadOnlyList<ControlPlanParameterLine>?>([line]),
            },
            creating: true);
        ControlPlanRules.Check(changed, new ControlPlanFields { Code = new Optional<string?>("X") }, creating: false);
        ControlPlanRules.Check(
            changed,
            new ControlPlanFields { Parameters = new Optional<IReadOnlyList<ControlPlanParameterLine>?>([.. Enumerable.Repeat(line, ControlPlanRules.MaxParameters + 1)]) },
            creating: false);

        var keys = created.ConvertAll(f => f.PropertyName);
        foreach (var key in new[] { "code", "name", "trigger_stage", "sampling_method", "aql", "sampling_every_n", "parameters.0.name", "parameters.0.check_type", "parameters.0.sequence" })
        {
            Assert.Contains(key, keys);
        }

        Assert.Equal(["code", "parameters"], changed.ConvertAll(f => f.PropertyName));
    }
}
