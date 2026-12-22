// <copyright file="GelatoAutoBalanceSolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Constrained least-squares auto-balance solver using cyclic coordinate descent with box constraints
/// and a lactose sandiness guardrail, matching Laravel's "AutoBalanceSolver".
/// </summary>
public static class GelatoAutoBalanceSolver
{
    private const int MaxSweeps = 6000;
    private const double ToleranceGrams = 1e-7;

    /// <summary>Solves for ingredient weights in grams matching the requested targets and bounds.</summary>
    /// <param name="ingredients">The candidate ingredient pool with optional min/max gram bounds.</param>
    /// <param name="targets">The target batch weight and physico-chemical targets.</param>
    /// <param name="category">The recipe category.</param>
    /// <returns>The auto-balance solution and residuals.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">Thrown when target weight is non-positive or the pool is empty.</exception>
    public static GelatoBalanceResultDto Solve(
        IReadOnlyList<GelatoBalancingLine> ingredients,
        GelatoAutoBalanceTargets targets,
        string category)
    {
        ArgumentNullException.ThrowIfNull(ingredients);
        ArgumentNullException.ThrowIfNull(targets);

        var weight = (double)targets.Weight;
        if (weight <= 0d)
        {
            throw ArtisanalGelatoErrors.RuleViolation("The target batch weight must be positive.");
        }

        if (ingredients.Count == 0)
        {
            throw ArtisanalGelatoErrors.RuleViolation("Choose at least one ingredient to balance.");
        }

        var rows = BuildRows(ingredients, targets, weight);
        var solution = Descend(ingredients, rows, weight);
        var guardApplied = false;

        for (var pass = 0; pass < 3; pass++)
        {
            var metrics = GelatoRecipeBalancingEngine.Analyze(LinesFrom(ingredients, solution), category);
            if (metrics.SlngPercent <= metrics.SlngMaxSafeThreshold)
            {
                break;
            }

            guardApplied = true;
            rows["slng_ceiling"] = new SolverRow(
                [.. ingredients.Select(i => (double)i.SlngPercent)],
                (double)metrics.SlngMaxSafeThreshold * 0.97d * weight,
                weight,
                3.0d);
            solution = Descend(ingredients, rows, weight);
        }

        var weights = new Dictionary<Guid, decimal>();
        var roundedWeights = new double[ingredients.Count];
        for (var i = 0; i < ingredients.Count; i++)
        {
            var rounded = GelatoMath.Round((decimal)solution[i], 2);
            weights[ingredients[i].IngredientId] = rounded;
            roundedWeights[i] = (double)rounded;
        }

        var achieved = GelatoRecipeBalancingEngine.Analyze(LinesFrom(ingredients, roundedWeights), category);
        var residuals = ComputeResiduals(targets, achieved);
        var allMet = residuals.Values.All(r => r.Met);

        return new GelatoBalanceResultDto
        {
            Mode = "auto_balance",
            Status = allMet ? "EXACT" : "CLOSEST_FEASIBLE",
            Weights = weights,
            Achieved = achieved,
            Residuals = residuals,
            SlngGuardApplied = guardApplied,
        };
    }

    private static Dictionary<string, SolverRow> BuildRows(
        IReadOnlyList<GelatoBalancingLine> ingredients,
        GelatoAutoBalanceTargets targets,
        double weight)
    {
        var rows = new Dictionary<string, SolverRow>(StringComparer.Ordinal)
        {
            ["weight"] = new SolverRow([.. Enumerable.Repeat(1.0d, ingredients.Count)], weight, weight / 100.0d, 4.0d),
        };

        if (targets.Pod is { } pod)
        {
            rows["pod"] = new SolverRow(
                [.. ingredients.Select(i => (double)i.Pod)],
                (double)pod * weight / 10.0d,
                weight / 10.0d,
                1.0d);
        }

        if (targets.Pac is { } pac)
        {
            const double saltFactor = (double)GelatoRecipeBalancingEngine.MilkSaltsFactor;
            rows["pac"] = new SolverRow(
                [.. ingredients.Select(i => (double)i.Pac + (saltFactor * (double)i.SlngPercent))],
                (double)pac * weight / 10.0d,
                weight / 10.0d,
                1.0d);
        }

        if (targets.TotalFat is { } totalFat)
        {
            rows["total_fat"] = new SolverRow(
                [.. ingredients.Select(i => (double)(i.MilkFatPercent + i.OtherFatPercent))],
                (double)totalFat * weight,
                weight,
                1.0d);
        }

        if (targets.Slng is { } slng)
        {
            rows["slng"] = new SolverRow(
                [.. ingredients.Select(i => (double)i.SlngPercent)],
                (double)slng * weight,
                weight,
                1.0d);
        }

        if (targets.TotalSolids is { } totalSolids)
        {
            rows["total_solids"] = new SolverRow(
                [.. ingredients.Select(i => (double)i.TotalSolidsPercent)],
                (double)totalSolids * weight,
                weight,
                1.0d);
        }

        return rows;
    }

    private static double[] Descend(
        IReadOnlyList<GelatoBalancingLine> ingredients,
        Dictionary<string, SolverRow> rows,
        double weight)
    {
        var count = ingredients.Count;
        var lower = new double[count];
        var upper = new double[count];
        var w = new double[count];

        for (var i = 0; i < count; i++)
        {
            lower[i] = Math.Max(0.0d, (double)(ingredients[i].MinGrams ?? 0m));
            upper[i] = ingredients[i].MaxGrams is { } maxGrams ? Math.Max(0.0d, (double)maxGrams) : weight;
            w[i] = Math.Min(upper[i], Math.Max(lower[i], weight / count));
        }

        var residual = new Dictionary<string, double>(rows.Count, StringComparer.Ordinal);
        foreach (var (key, row) in rows)
        {
            var r = -row.Target;
            for (var i = 0; i < count; i++)
            {
                r += row.Coefficients[i] * w[i];
            }

            residual[key] = r;
        }

        for (var sweep = 0; sweep < MaxSweeps; sweep++)
        {
            var largestStep = 0.0d;
            for (var j = 0; j < count; j++)
            {
                var gradient = 0.0d;
                var curvature = 0.0d;

                foreach (var (key, row) in rows)
                {
                    var a = row.Coefficients[j];
                    var factor = row.Rho / (row.Scale * row.Scale);
                    gradient += factor * residual[key] * a;
                    curvature += factor * a * a;
                }

                if (curvature <= 0.0d)
                {
                    continue;
                }

                var next = Math.Min(upper[j], Math.Max(lower[j], w[j] - (gradient / curvature)));
                var step = next - w[j];
                if (step != 0.0d)
                {
                    foreach (var (key, row) in rows)
                    {
                        residual[key] += row.Coefficients[j] * step;
                    }

                    w[j] = next;
                    largestStep = Math.Max(largestStep, Math.Abs(step));
                }
            }

            if (largestStep < ToleranceGrams)
            {
                break;
            }
        }

        return w;
    }

    private static List<GelatoBalancingLine> LinesFrom(IReadOnlyList<GelatoBalancingLine> ingredients, double[] weights)
    {
        var result = new List<GelatoBalancingLine>(ingredients.Count);
        for (var i = 0; i < ingredients.Count; i++)
        {
            var ing = ingredients[i];
            result.Add(ing with { Grams = Math.Max(0m, (decimal)weights[i]) });
        }

        return result;
    }

    private static Dictionary<string, GelatoAutoBalanceResidualDto> ComputeResiduals(
        GelatoAutoBalanceTargets targets,
        GelatoBalancingMetricsDto achieved)
    {
        var result = new Dictionary<string, GelatoAutoBalanceResidualDto>(StringComparer.Ordinal);
        AddResidual(result, "weight", targets.Weight, achieved.TotalGrams, 0.5m);
        if (targets.Pod is { } pod)
        {
            AddResidual(result, "pod", pod, achieved.Pod, 1.0m);
        }

        if (targets.Pac is { } pac)
        {
            AddResidual(result, "pac", pac, achieved.Pac, 1.0m);
        }

        if (targets.TotalFat is { } fat)
        {
            AddResidual(result, "total_fat", fat, achieved.TotalFatPercent, 0.1m);
        }

        if (targets.Slng is { } slng)
        {
            AddResidual(result, "slng", slng, achieved.SlngPercent, 0.1m);
        }

        if (targets.TotalSolids is { } solids)
        {
            AddResidual(result, "total_solids", solids, achieved.TotalSolidsPercent, 0.1m);
        }

        return result;
    }

    private static void AddResidual(
        Dictionary<string, GelatoAutoBalanceResidualDto> result,
        string key,
        decimal target,
        decimal achieved,
        decimal tolerance)
    {
        result[key] = new GelatoAutoBalanceResidualDto
        {
            Target = target,
            Achieved = achieved,
            Residual = GelatoMath.Round(achieved - target, 3),
            Met = Math.Abs(achieved - target) <= tolerance,
        };
    }

    private sealed record SolverRow(double[] Coefficients, double Target, double Scale, double Rho);
}
