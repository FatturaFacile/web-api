// <copyright file="CreateBudgetDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Handles <see cref="CreateBudgetDriverCommand"/>.</summary>
/// <param name="store">The draft and dimension checks.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateBudgetDriverCommandHandler(BudgetLineStore store, IRepository<BudgetDriver> drivers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateBudgetDriverCommand, BudgetDriverDto>
{
    /// <inheritdoc/>
    public Task<BudgetDriverDto> Handle(CreateBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDriverDto> HandleCoreAsync(CreateBudgetDriverCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var driver = new BudgetDriver { VersionId = version.Id };
        BudgetDriverRules.Apply(driver, request);
        await store.EnsureDimensionsAsync(new BudgetLineKey(driver.AccountId, driver.CostCenterId, driver.ProjectId), cancellationToken).ConfigureAwait(false);
        BudgetDriverRules.EnsureSpreadable(version, driver);
        await drivers.AddAsync(driver, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetDriverDto>(driver);
    }
}
