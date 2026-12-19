// <copyright file="OffboardingTaskPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Plans the tasks of an offboarding checklist from a template, or from the default tasks when there is no template.</summary>
/// <param name="translator">The translator of the task titles.</param>
public sealed class OffboardingTaskPlanner(ITranslator translator)
{
    private const string AssetReturnKey = "hr.offboarding.task_asset_return";

    /// <summary>Plans the tasks.</summary>
    /// <param name="template">The template, or <see langword="null"/> for the default tasks.</param>
    /// <param name="assets">The names of the assets handed to the employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tasks, in order; a task of code asset_return is repeated for each asset.</returns>
    public Task<IReadOnlyList<OffboardingTaskPlan>> PlanAsync(OnboardingTemplate? template, IReadOnlyList<string> assets, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assets);
        return PlanCoreAsync(template, assets, cancellationToken);
    }

    private async Task<IReadOnlyList<OffboardingTaskPlan>> PlanCoreAsync(OnboardingTemplate? template, IReadOnlyList<string> assets, CancellationToken cancellationToken)
    {
        var source = template is null ? await DefaultTasksAsync(cancellationToken).ConfigureAwait(false) : OnboardingTemplateTasks.Read(template.Tasks);
        var plans = new List<OffboardingTaskPlan>();
        foreach (var task in source)
        {
            var code = task.Code is { } known && OffboardingTaskCodes.All.Contains(known, StringComparer.Ordinal) ? known : OffboardingTaskCodes.Custom;
            var due = task.DueAfterDays ?? 0;
            if (!string.Equals(code, OffboardingTaskCodes.AssetReturn, StringComparison.Ordinal))
            {
                plans.Add(new OffboardingTaskPlan(task.Title, code, due));
                continue;
            }

            foreach (var asset in assets)
            {
                plans.Add(new OffboardingTaskPlan(await AssetTitleAsync(asset, cancellationToken).ConfigureAwait(false), code, due));
            }
        }

        return plans;
    }

    private async Task<IReadOnlyList<OnboardingTemplateTaskDto>> DefaultTasksAsync(CancellationToken cancellationToken) =>
    [
        new(await AssetTitleAsync(string.Empty, cancellationToken).ConfigureAwait(false), 0, OffboardingTaskCodes.AssetReturn),
        new(await TitleAsync("hr.offboarding.task_access_revocation", "Revoke access to systems and premises", cancellationToken).ConfigureAwait(false), 0, OffboardingTaskCodes.AccessRevocation),
        new(await TitleAsync("hr.offboarding.task_exit_interview", "Hold the exit interview", cancellationToken).ConfigureAwait(false), -3, OffboardingTaskCodes.ExitInterview),
        new(await TitleAsync("hr.offboarding.task_final_settlement", "Final settlement of salary, leave and expenses", cancellationToken).ConfigureAwait(false), 5, OffboardingTaskCodes.FinalSettlement),
    ];

    private async Task<string> AssetTitleAsync(string asset, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["asset"] = asset };
        return await translator.TranslateAsync(AssetReturnKey, locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? ("Return asset: " + asset);
    }

    private async Task<string> TitleAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;
}
