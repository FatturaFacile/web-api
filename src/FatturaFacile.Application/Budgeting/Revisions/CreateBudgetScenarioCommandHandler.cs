// <copyright file="CreateBudgetScenarioCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Handles <see cref="CreateBudgetScenarioCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="copier">The copier.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBudgetScenarioCommandHandler(
    IRepository<BudgetVersion> versions,
    BudgetVersionCopier copier,
    BudgetAuditTrail audit,
    BudgetVersionPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateBudgetScenarioCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(CreateBudgetScenarioCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(CreateBudgetScenarioCommand request, CancellationToken cancellationToken)
    {
        var source = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var percent = request.AdjustmentPercent.Value ?? 0m;
        var scenario = BudgetVersionCopier.DraftOf(source, request.Name.Value!, request.Description.Value, BudgetVersionTypes.Scenario);
        scenario.ScenarioKind = request.ScenarioKind.Value;
        await copier.CopyAsync(source, scenario, 1m + (percent / 100m), cancellationToken).ConfigureAwait(false);

        var details = new BudgetAuditDetails
        {
            ToStatus = scenario.Status,
            Payload = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["base_id"] = source.Id,
                ["kind"] = scenario.ScenarioKind,
                ["adjustment_percent"] = percent.ToString(CultureInfo.InvariantCulture),
            },
        };
        await audit.RecordAsync(scenario.Id, "scenario", details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(scenario, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }
}
