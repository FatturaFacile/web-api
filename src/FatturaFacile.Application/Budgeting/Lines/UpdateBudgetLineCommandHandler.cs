// <copyright file="UpdateBudgetLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Handles <see cref="UpdateBudgetLineCommand"/>.</summary>
/// <param name="store">The line store.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateBudgetLineCommandHandler(BudgetLineStore store, IRepository<BudgetLine> lines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateBudgetLineCommand, BudgetLineDto>
{
    /// <inheritdoc/>
    public Task<BudgetLineDto> Handle(UpdateBudgetLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(BudgetLine line, UpdateBudgetLineCommand request)
    {
        line.Amount = request.Amount.Value is { } amount ? BudgetNumbers.Round(amount, 2) : line.Amount;
        if (request.Quantity.HasValue)
        {
            line.Quantity = request.Quantity.Value is { } quantity ? BudgetNumbers.Round(quantity, 3) : null;
        }

        if (request.UnitPrice.HasValue)
        {
            line.UnitPrice = request.UnitPrice.Value is { } price ? BudgetNumbers.Round(price, 4) : null;
        }

        line.Notes = request.Notes.HasValue ? request.Notes.Value : line.Notes;
        line.Source = BudgetLineSources.Manual;
        line.DriverId = null;
    }

    private async Task<BudgetLineDto> HandleCoreAsync(UpdateBudgetLineCommand request, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.LineNotFound();
        var version = await store.OpenDraftAsync(line.VersionId, cancellationToken).ConfigureAwait(false);
        var key = new BudgetLineKey(
            request.AccountId.Value ?? line.AccountId,
            request.CostCenterId.HasValue ? request.CostCenterId.Value : line.CostCenterId,
            request.ProjectId.HasValue ? request.ProjectId.Value : line.ProjectId);
        await store.EnsureDimensionsAsync(key, cancellationToken).ConfigureAwait(false);
        var period = request.Period.Value ?? line.Period;
        var same = await store.OfAsync(version.Id, key, cancellationToken).ConfigureAwait(false);
        if (same.Any(l => l.Period == period && l.Id != line.Id))
        {
            throw BudgetErrors.LineDuplicate();
        }

        (line.AccountId, line.CostCenterId, line.ProjectId, line.Period) = (key.AccountId, key.CostCenterId, key.ProjectId, period);
        Apply(line, request);
        lines.Update(line);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetLineDto>(line);
    }
}
