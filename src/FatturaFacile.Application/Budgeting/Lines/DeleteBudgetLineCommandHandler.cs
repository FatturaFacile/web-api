// <copyright file="DeleteBudgetLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Handles <see cref="DeleteBudgetLineCommand"/>.</summary>
/// <param name="store">The line store.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBudgetLineCommandHandler(BudgetLineStore store, IRepository<BudgetLine> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBudgetLineCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBudgetLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBudgetLineCommand request, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.LineNotFound();
        _ = await store.OpenDraftAsync(line.VersionId, cancellationToken).ConfigureAwait(false);
        lines.Remove(line);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
