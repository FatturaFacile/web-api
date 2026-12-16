// <copyright file="GenerateBudgetDriversCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Handles <see cref="GenerateBudgetDriversCommand"/>.</summary>
/// <param name="store">The draft check.</param>
/// <param name="generator">The generator.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateBudgetDriversCommandHandler(
    BudgetLineStore store,
    BudgetDriverGenerator generator,
    IRepository<BudgetDriver> drivers,
    IRepository<BudgetLine> lines,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateBudgetDriversCommand, BudgetDriversGeneratedDto>
{
    /// <inheritdoc/>
    public Task<BudgetDriversGeneratedDto> Handle(GenerateBudgetDriversCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDriversGeneratedDto> HandleCoreAsync(GenerateBudgetDriversCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var versionId = version.Id;
        var active = await drivers.ListAsync(d => d.VersionId == versionId && d.IsActive, cancellationToken).ConfigureAwait(false);
        var sheet = await BudgetLineSheet.LoadAsync(lines, versionId, cancellationToken).ConfigureAwait(false);
        var count = 0;

        // The identifiers are UUIDv7, so ordering by them is ordering by creation.
        foreach (var driver in active.OrderBy(d => d.Id))
        {
            count += (await generator.GenerateAsync(version, driver, sheet, cancellationToken).ConfigureAwait(false)).Count;
        }

        sheet.RemoveReleased();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BudgetDriversGeneratedDto(active.Count, count);
    }
}
