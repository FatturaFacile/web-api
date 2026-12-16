// <copyright file="DeleteBudgetDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Handles <see cref="DeleteBudgetDriverCommand"/>.</summary>
/// <param name="store">The draft check.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetDriverCommandHandler(BudgetLineStore store, IRepository<BudgetDriver> drivers, IRepository<BudgetLine> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBudgetDriverCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.DriverNotFound();
        _ = await store.OpenDraftAsync(driver.VersionId, cancellationToken).ConfigureAwait(false);
        var driverId = driver.Id;
        foreach (var line in await lines.ListAsync(l => l.DriverId == driverId, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        drivers.Remove(driver);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
