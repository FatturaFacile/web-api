// <copyright file="ChangeConsortiumRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The change consortium run command handler.</summary>
/// <param name="runs">The runs.</param>
/// <param name="runLines">The run lines.</param>
/// <param name="drafter">The drafter.</param>
/// <param name="views">The views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeConsortiumRunCommandHandler(
    IRepository<ConsortiumRun> runs,
    IRepository<ConsortiumRunLine> runLines,
    RequisitionDrafter drafter,
    ConsortiumViews views,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ChangeConsortiumRunCommand, ConsortiumRunDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumRunDto> Handle(ChangeConsortiumRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Allowed(ConsortiumRunAction action, string status) => action switch
    {
        ConsortiumRunAction.Approve => status is OptimizationVocabulary.RunDraft,
        ConsortiumRunAction.Order => status is OptimizationVocabulary.RunApproved,
        _ => status is OptimizationVocabulary.RunDraft or OptimizationVocabulary.RunApproved,
    };

    private async Task<ConsortiumRunDto> HandleCoreAsync(ChangeConsortiumRunCommand request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("consortium_run_not_found");
        if (!Allowed(request.Action, run.Status))
        {
            throw OptimizationErrors.Conflict("consortium_run_state_invalid", ("status", run.Status));
        }

        switch (request.Action)
        {
            case ConsortiumRunAction.Approve:
                run.Status = OptimizationVocabulary.RunApproved;
                run.ApprovedBy = currentUser.UserId;
                run.ApprovedAt = clock.UtcNow;
                break;
            case ConsortiumRunAction.Order:
                await OrderAsync(run, cancellationToken).ConfigureAwait(false);
                break;
            default:
                run.Status = OptimizationVocabulary.RunCancelled;
                break;
        }

        runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.RunWithLinesAsync(run, cancellationToken).ConfigureAwait(false);
    }

    private async Task OrderAsync(ConsortiumRun run, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(run.ConsortiumId, cancellationToken).ConfigureAwait(false);
        var lines = (await runLines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.ItemSku, StringComparer.Ordinal)
            .Select(l => new RequisitionDraftLine(l.ItemSku + " - " + l.ItemName, l.TotalQuantity, l.UnitPrice, consortium.SupplierId))
            .ToList();
        var title = string.Create(CultureInfo.InvariantCulture, $"Consortium {consortium.Code} {run.RunDate:yyyy-MM-dd}");
        var requisition = await drafter.CreateAsync(title, "Purchasing consortium " + consortium.Name, lines, cancellationToken).ConfigureAwait(false);
        run.Status = OptimizationVocabulary.RunOrdered;
        run.PurchaseRequisitionId = requisition.Id;
        run.PurchaseRequisitionNumber = requisition.RequisitionNumber;
        run.OrderedAt = clock.UtcNow;
    }
}
