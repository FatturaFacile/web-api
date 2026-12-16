// <copyright file="CopyBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="CopyBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="copier">The copier.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CopyBudgetVersionCommandHandler(IRepository<BudgetVersion> versions, BudgetVersionCopier copier, BudgetVersionPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<CopyBudgetVersionCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(CopyBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(CopyBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var source = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var copy = BudgetVersionCopier.DraftOf(source, request.Name.Value!, request.Description.Value, request.VersionType.Value ?? BudgetVersionTypes.Forecast);
        await copier.CopyAsync(source, copy, 1m, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(copy, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }
}
