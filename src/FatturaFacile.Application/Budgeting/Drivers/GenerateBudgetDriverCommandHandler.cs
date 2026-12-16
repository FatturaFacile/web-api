// <copyright file="GenerateBudgetDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Handles <see cref="GenerateBudgetDriverCommand"/>.</summary>
/// <param name="store">The draft check.</param>
/// <param name="generator">The generator.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GenerateBudgetDriverCommandHandler(
    BudgetLineStore store,
    BudgetDriverGenerator generator,
    IRepository<BudgetDriver> drivers,
    IRepository<BudgetLine> lines,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<GenerateBudgetDriverCommand, IReadOnlyList<BudgetLineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BudgetLineDto>> Handle(GenerateBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BudgetLineDto>> HandleCoreAsync(GenerateBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.DriverNotFound();
        var version = await store.OpenDraftAsync(driver.VersionId, cancellationToken).ConfigureAwait(false);
        var sheet = await BudgetLineSheet.LoadAsync(lines, version.Id, cancellationToken).ConfigureAwait(false);
        var written = await generator.GenerateAsync(version, driver, sheet, cancellationToken).ConfigureAwait(false);
        sheet.RemoveReleased();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. written.Select(mapper.Map<BudgetLineDto>)];
    }
}
