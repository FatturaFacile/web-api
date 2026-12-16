// <copyright file="UpdateBudgetDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Handles <see cref="UpdateBudgetDriverCommand"/>.</summary>
/// <param name="store">The draft and dimension checks.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateBudgetDriverCommandHandler(BudgetLineStore store, IRepository<BudgetDriver> drivers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateBudgetDriverCommand, BudgetDriverDto>
{
    /// <inheritdoc/>
    public Task<BudgetDriverDto> Handle(UpdateBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDriverDto> HandleCoreAsync(UpdateBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.DriverNotFound();
        var version = await store.OpenDraftAsync(driver.VersionId, cancellationToken).ConfigureAwait(false);
        BudgetDriverRules.Apply(driver, request);
        await store.EnsureDimensionsAsync(new BudgetLineKey(driver.AccountId, driver.CostCenterId, driver.ProjectId), cancellationToken).ConfigureAwait(false);
        BudgetDriverRules.EnsureSpreadable(version, driver);
        drivers.Update(driver);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetDriverDto>(driver);
    }
}
