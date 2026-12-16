// <copyright file="DeleteBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="DeleteBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetVersionCommandHandler(IRepository<BudgetVersion> versions, IRepository<BudgetLine> lines, IRepository<BudgetDriver> drivers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBudgetVersionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        BudgetVersionRules.EnsureDraft(version);
        var versionId = version.Id;
        foreach (var line in await lines.ListAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        foreach (var driver in await drivers.ListAsync(d => d.VersionId == versionId, cancellationToken).ConfigureAwait(false))
        {
            drivers.Remove(driver);
        }

        versions.Remove(version);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
