// <copyright file="TransferBudgetAmountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Handles <see cref="TransferBudgetAmountCommand"/>.</summary>
/// <param name="store">The draft and dimension checks.</param>
/// <param name="lines">The lines.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransferBudgetAmountCommandHandler(BudgetLineStore store, IRepository<BudgetLine> lines, BudgetAuditTrail audit, IUnitOfWork unitOfWork)
    : IRequestHandler<TransferBudgetAmountCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(TransferBudgetAmountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BudgetLineKey KeyOf(BudgetTransferEnd end) => new(end.AccountId.Value!.Value, end.CostCenterId.Value, end.ProjectId.Value);

    private static Dictionary<string, object?> Describe(BudgetLineKey key) => new(StringComparer.Ordinal)
    {
        ["account_id"] = key.AccountId,
        ["cost_center_id"] = key.CostCenterId,
        ["project_id"] = key.ProjectId,
    };

    private static BudgetLineValues ValuesOf(BudgetLine? line, decimal amount) => new(amount, BudgetLineSources.Manual)
    {
        Notes = line?.Notes,
        Quantity = line?.Quantity,
        UnitPrice = line?.UnitPrice,
    };

    private async Task<bool> HandleCoreAsync(TransferBudgetAmountCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var from = KeyOf(request.From!);
        var to = KeyOf(request.To!);
        if (from == to)
        {
            throw BudgetErrors.TransferSame();
        }

        await store.EnsureDimensionsAsync(from, cancellationToken).ConfigureAwait(false);
        await store.EnsureDimensionsAsync(to, cancellationToken).ConfigureAwait(false);

        var period = request.Period.Value!.Value;
        var amount = Math.Round(request.Amount.Value!.Value, 2, MidpointRounding.ToZero);
        var sheet = await BudgetLineSheet.LoadAsync(lines, version.Id, cancellationToken).ConfigureAwait(false);
        var source = sheet.Find(from, period);
        if (source is null || source.Amount < amount)
        {
            throw BudgetErrors.TransferInsufficient();
        }

        var target = sheet.Find(to, period);
        _ = await sheet.WriteAsync(from, period, ValuesOf(source, source.Amount - amount), cancellationToken).ConfigureAwait(false);
        _ = await sheet.WriteAsync(to, period, ValuesOf(target, (target?.Amount ?? 0m) + amount), cancellationToken).ConfigureAwait(false);

        var details = new BudgetAuditDetails
        {
            Comment = request.Comment.Value,
            Payload = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["from"] = Describe(from),
                ["to"] = Describe(to),
                ["period"] = period,
                ["amount"] = BudgetNumbers.Amount(amount),
            },
        };
        await audit.RecordAsync(version.Id, "transfer", details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
