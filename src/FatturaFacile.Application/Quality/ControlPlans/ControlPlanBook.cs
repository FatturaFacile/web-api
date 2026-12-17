// <copyright file="ControlPlanBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Reads, checks and writes control plans with their parameters.</summary>
/// <param name="plans">The plans.</param>
/// <param name="parameters">The parameters.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="products">The products.</param>
/// <param name="categories">The product categories.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ControlPlanBook(
    IRepository<QualityControlPlan> plans,
    IRepository<QualityCheckParameter> parameters,
    IRepository<QualityInspection> inspections,
    IRepository<CatalogProduct> products,
    IRepository<ProductCategory> categories,
    NonconformityJournal journal,
    IMapper mapper)
{
    /// <summary>Gets a plan or fails.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored plan.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist.</exception>
    public async Task<QualityControlPlan> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw InspectionErrors.PlanNotFound();

    /// <summary>Gets the parameters of a plan, in order.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameters.</returns>
    public async Task<IReadOnlyList<QualityCheckParameter>> ParametersAsync(Guid planId, CancellationToken cancellationToken)
    {
        var found = await parameters.ListAsync(p => p.ControlPlanId == planId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(p => p.Sequence).ThenBy(p => p.Id)];
    }

    /// <summary>Describes plans with their parameters.</summary>
    /// <param name="found">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views by plan.</returns>
    public async Task<IReadOnlyDictionary<Guid, ControlPlanDto>> DescribeAsync(IReadOnlyCollection<QualityControlPlan> found, CancellationToken cancellationToken)
    {
        var ids = found.Select(p => p.Id).ToArray();
        var lines = await parameters.ListAsync(p => ids.Contains(p.ControlPlanId), cancellationToken).ConfigureAwait(false);
        var byPlan = lines.ToLookup(p => p.ControlPlanId);
        return found.ToDictionary(
            p => p.Id,
            p => mapper.Map<ControlPlanDto>(p) with
            {
                Parameters = [.. byPlan[p.Id].OrderBy(x => x.Sequence).ThenBy(x => x.Id).Select(mapper.Map<ControlPlanParameterDto>)],
            });
    }

    /// <summary>Describes one plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="lines">The parameters.</param>
    /// <returns>The view.</returns>
    public ControlPlanDto Describe(QualityControlPlan plan, IEnumerable<QualityCheckParameter> lines) =>
        mapper.Map<ControlPlanDto>(plan) with { Parameters = [.. lines.OrderBy(x => x.Sequence).Select(mapper.Map<ControlPlanParameterDto>)] };

    /// <summary>Tells whether inspections used a plan.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether it is used.</returns>
    public Task<bool> IsUsedAsync(Guid planId, CancellationToken cancellationToken) => inspections.AnyAsync(i => i.ControlPlanId == planId, cancellationToken);

    /// <summary>Copies the sent fields to a plan and checks the result.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="body">The sent fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The plan is not consistent.</exception>
    public Task ApplyAsync(QualityControlPlan plan, ControlPlanFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(body);
        return ApplyCoreAsync(plan, body, cancellationToken);
    }

    /// <summary>Stores the parameters sent with a plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored parameters.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The plan is not consistent.</exception>
    public Task<IReadOnlyList<QualityCheckParameter>> AddParametersAsync(QualityControlPlan plan, IReadOnlyList<ControlPlanParameterLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(lines);
        return AddParametersCoreAsync(plan, lines, cancellationToken);
    }

    /// <summary>Removes the parameters of a plan.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveParametersAsync(Guid planId, CancellationToken cancellationToken)
    {
        foreach (var parameter in await ParametersAsync(planId, cancellationToken).ConfigureAwait(false))
        {
            parameters.Remove(parameter);
        }
    }

    /// <summary>Records a plan change in the audit ledger.</summary>
    /// <param name="action">The action.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(string action, QualityControlPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = plan.Code, ["version"] = plan.Version, ["stage"] = plan.TriggerStage };
        return journal.AuditAsync(action, nameof(QualityControlPlan), plan.Id, details, cancellationToken);
    }

    private static void Normalize(QualityControlPlan plan)
    {
        if (!string.Equals(plan.SamplingMethod, QualityInspectionVocabulary.PeriodicEveryN, StringComparison.Ordinal))
        {
            plan.SamplingEveryN = null;
        }
        else if (plan.SamplingEveryN is null)
        {
            throw InspectionErrors.SamplingEveryNRequired();
        }

        if (!string.Equals(plan.SamplingMethod, QualityInspectionVocabulary.Aql, StringComparison.Ordinal))
        {
            plan.Aql = null;
        }
        else if (plan.Aql is null)
        {
            throw InspectionErrors.AqlRequired();
        }

        if (plan.ProductId is null && plan.ProductCategoryId is null)
        {
            throw InspectionErrors.PlanScopeRequired();
        }
    }

    private async Task ApplyCoreAsync(QualityControlPlan plan, ControlPlanFields body, CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();
        if (body.ProductId.Value is { } productId && !await products.AnyAsync(x => x.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
        }

        if (body.ProductCategoryId.Value is { } categoryId && !await categories.AnyAsync(x => x.Id == categoryId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_category_id", "The selected product category id is invalid.");
        }

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        plan.Name = body.Name.HasValue ? body.Name.Value! : plan.Name;
        plan.ProductId = body.ProductId.HasValue ? body.ProductId.Value : plan.ProductId;
        plan.ProductCategoryId = body.ProductCategoryId.HasValue ? body.ProductCategoryId.Value : plan.ProductCategoryId;
        plan.TriggerStage = body.TriggerStage.HasValue ? body.TriggerStage.Value! : plan.TriggerStage;
        plan.SamplingMethod = body.SamplingMethod.HasValue ? body.SamplingMethod.Value! : plan.SamplingMethod;
        plan.SamplingEveryN = body.SamplingEveryN.HasValue ? body.SamplingEveryN.Value : plan.SamplingEveryN;
        plan.Aql = body.Aql.HasValue ? body.Aql.Value : plan.Aql;
        plan.InspectionLevel = body.InspectionLevel.Value ?? plan.InspectionLevel;
        plan.IsActive = body.IsActive.Value ?? plan.IsActive;
        plan.IsMandatory = body.IsMandatory.Value ?? plan.IsMandatory;
        plan.Instructions = body.Instructions.HasValue ? body.Instructions.Value : plan.Instructions;
        Normalize(plan);
    }

    private async Task<IReadOnlyList<QualityCheckParameter>> AddParametersCoreAsync(QualityControlPlan plan, IReadOnlyList<ControlPlanParameterLine> lines, CancellationToken cancellationToken)
    {
        var added = new List<QualityCheckParameter>(lines.Count);
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var quantitative = string.Equals(line.CheckType.Value, QualityInspectionVocabulary.Quantitative, StringComparison.Ordinal);
            var parameter = new QualityCheckParameter
            {
                ControlPlanId = plan.Id,
                Sequence = line.Sequence.Value ?? (index + 1),
                Name = line.Name.Value!,
                CheckType = line.CheckType.Value!,
                NominalValue = quantitative ? line.NominalValue.Value : null,
                LowerLimit = quantitative ? line.LowerLimit.Value : null,
                UpperLimit = quantitative ? line.UpperLimit.Value : null,
                Unit = quantitative ? line.Unit.Value : null,
                IsCritical = line.IsCritical.Value ?? false,
                InstrumentType = line.InstrumentType.Value,
            };
            if (parameter.LowerLimit > parameter.UpperLimit)
            {
                throw InspectionErrors.LimitsInverted();
            }

            added.Add(parameter);
            await parameters.AddAsync(parameter, cancellationToken).ConfigureAwait(false);
        }

        return added;
    }
}
