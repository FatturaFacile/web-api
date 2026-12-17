// <copyright file="RemoveQualityEightDActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="RemoveQualityEightDActionCommand"/>.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="actions">The tasks.</param>
/// <param name="capaActions">The CAPA actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveQualityEightDActionCommandHandler(QualityEightDBook book, IRepository<QmcEightDAction> actions, IRepository<QualityCapaAction> capaActions, IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveQualityEightDActionCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(RemoveQualityEightDActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QualityEightDDto> HandleCoreAsync(RemoveQualityEightDActionCommand request, CancellationToken cancellationToken)
    {
        var report = await book.Reports.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var action = await actions.GetByIdAsync(request.ActionId, cancellationToken).ConfigureAwait(false);
        if (action is null || action.EightDId != report.Id)
        {
            throw QmcErrors.EightDActionNotFound();
        }

        var mirror = action.CapaActionId is { } id ? await capaActions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (mirror is not null && !QualityVocabulary.SettledActionStatuses.Contains(mirror.Status, StringComparer.Ordinal))
        {
            _ = await book.Reports.Capa.MoveAsync(mirror, [mirror.Status], QualityVocabulary.Cancelled, "QMS_CAPA_CANCELLED", cancellationToken).ConfigureAwait(false);
        }

        actions.Remove(action);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
