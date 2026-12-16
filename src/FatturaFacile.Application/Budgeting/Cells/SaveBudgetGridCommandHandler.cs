// <copyright file="SaveBudgetGridCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>Handles <see cref="SaveBudgetGridCommand"/>.</summary>
/// <param name="store">The draft and dimension checks.</param>
/// <param name="lines">The lines.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveBudgetGridCommandHandler(BudgetLineStore store, IRepository<BudgetLine> lines, BudgetAuditTrail audit, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveBudgetGridCommand, BudgetGridSavedDto>
{
    private const int MaxAuditedChanges = 300;

    /// <inheritdoc/>
    public Task<BudgetGridSavedDto> Handle(SaveBudgetGridCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static async Task SaveCellAsync(
        BudgetLineSheet sheet,
        BudgetGridSlotDto slot,
        BudgetLineKey key,
        BudgetGridCellFields cell,
        List<Dictionary<string, object?>> changes,
        CancellationToken cancellationToken)
    {
        var parts = slot.ToPeriod - slot.FromPeriod + 1;
        var amounts = BudgetGridSlots.Split(cell.Amount.Value!.Value, parts, 2);
        var quantities = cell.Quantity.Value is { } quantity ? BudgetGridSlots.Split(quantity, parts, 3) : null;
        for (var index = 0; index < parts; index++)
        {
            var period = slot.FromPeriod + index;
            var before = sheet.Find(key, period)?.Amount;
            var values = new BudgetLineValues(amounts[index], BudgetLineSources.Manual)
            {
                Notes = cell.Notes.Value,
                Quantity = quantities?[index],
                UnitPrice = cell.UnitPrice.Value is { } price ? BudgetNumbers.Round(price, 4) : null,
            };
            _ = await sheet.WriteAsync(key, period, values, cancellationToken).ConfigureAwait(false);
            changes.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["account_id"] = key.AccountId,
                ["cost_center_id"] = key.CostCenterId,
                ["project_id"] = key.ProjectId,
                ["period"] = period,
                ["before"] = before is { } old ? BudgetNumbers.Amount(old) : null,
                ["after"] = BudgetNumbers.Amount(amounts[index]),
            });
        }
    }

    private async Task<BudgetGridSavedDto> HandleCoreAsync(SaveBudgetGridCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var cells = request.Cells.Value!;
        var slots = BudgetGridSlots.Of(version);
        var sheet = await BudgetLineSheet.LoadAsync(lines, version.Id, cancellationToken).ConfigureAwait(false);
        var checkedKeys = new HashSet<BudgetLineKey>();
        var changes = new List<Dictionary<string, object?>>();

        foreach (var cell in cells)
        {
            var number = cell.Slot.Value!.Value;
            var slot = number <= slots.Count ? slots[number - 1] : throw BudgetErrors.GridSlotRange(slots.Count);
            var key = new BudgetLineKey(cell.AccountId.Value!.Value, cell.CostCenterId.Value, cell.ProjectId.Value);
            if (checkedKeys.Add(key))
            {
                await store.EnsureDimensionsAsync(key, cancellationToken).ConfigureAwait(false);
            }

            await SaveCellAsync(sheet, slot, key, cell, changes, cancellationToken).ConfigureAwait(false);
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["cells"] = cells.Count, ["changes"] = changes.Take(MaxAuditedChanges).ToArray() };
        await audit.RecordAsync(version.Id, "grid_saved", new BudgetAuditDetails { Payload = payload }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BudgetGridSavedDto(cells.Count);
    }
}
