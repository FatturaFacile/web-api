// <copyright file="UpdateBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="UpdateBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateBudgetVersionCommandHandler(IRepository<BudgetVersion> versions, BudgetVersionPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBudgetVersionCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(UpdateBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(UpdateBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        BudgetVersionRules.EnsureDraft(version);
        BudgetVersionRules.Apply(version, request);
        await BudgetVersionRules.EnsureNameIsFreeAsync(versions, version, cancellationToken).ConfigureAwait(false);
        versions.Update(version);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(version, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }
}
