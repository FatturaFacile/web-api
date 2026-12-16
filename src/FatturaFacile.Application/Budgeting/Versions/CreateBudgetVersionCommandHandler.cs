// <copyright file="CreateBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="CreateBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBudgetVersionCommandHandler(IRepository<BudgetVersion> versions, BudgetVersionPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateBudgetVersionCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(CreateBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(CreateBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var version = new BudgetVersion { YearStart = new DateOnly(request.FiscalYear.Value!.Value, 1, 1) };
        BudgetVersionRules.Apply(version, request);
        await BudgetVersionRules.EnsureNameIsFreeAsync(versions, version, cancellationToken).ConfigureAwait(false);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(version, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }
}
