// <copyright file="DeleteRateCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="DeleteRateCardCommand"/>.</summary>
/// <param name="access">The management rights.</param>
/// <param name="book">The projects.</param>
/// <param name="cards">The rate cards.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRateCardCommandHandler(PrjAccess access, ProjectBook book, IRepository<PrjRateCard> cards, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRateCardCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRateCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRateCardCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.RateCardNotFound();
        if (card.ProjectId is { } projectId)
        {
            await access.EnsureCanManageAsync(await book.RequireAsync(projectId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        cards.Remove(card);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
