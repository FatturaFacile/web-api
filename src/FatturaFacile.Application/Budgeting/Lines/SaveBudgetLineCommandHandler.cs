// <copyright file="SaveBudgetLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Handles <see cref="SaveBudgetLineCommand"/>.</summary>
/// <param name="store">The line store.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveBudgetLineCommandHandler(BudgetLineStore store, IRepository<BudgetLine> lines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveBudgetLineCommand, BudgetLineDto>
{
    /// <inheritdoc/>
    public Task<BudgetLineDto> Handle(SaveBudgetLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetLineDto> HandleCoreAsync(SaveBudgetLineCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var key = new BudgetLineKey(request.AccountId.Value!.Value, request.CostCenterId.Value, request.ProjectId.Value);
        await store.EnsureDimensionsAsync(key, cancellationToken).ConfigureAwait(false);
        var period = request.Period.Value!.Value;
        var existing = (await store.OfAsync(version.Id, key, cancellationToken).ConfigureAwait(false)).FirstOrDefault(l => l.Period == period);
        var line = existing ?? new BudgetLine { VersionId = version.Id, AccountId = key.AccountId, CostCenterId = key.CostCenterId, ProjectId = key.ProjectId, Period = period };
        line.Amount = BudgetNumbers.Round(request.Amount.Value!.Value, 2);
        line.Quantity = request.Quantity.Value is { } quantity ? BudgetNumbers.Round(quantity, 3) : null;
        line.UnitPrice = request.UnitPrice.Value is { } price ? BudgetNumbers.Round(price, 4) : null;
        line.Notes = request.Notes.Value;
        line.Source = BudgetLineSources.Manual;
        line.DriverId = null;
        if (existing is null)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            lines.Update(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetLineDto>(line);
    }
}
