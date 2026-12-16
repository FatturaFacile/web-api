// <copyright file="ReleaseExclusionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Handles <see cref="ReleaseExclusionCommand"/>.</summary>
/// <param name="exclusions">The exclusions.</param>
/// <param name="reader">The exclusion reader.</param>
/// <param name="history">The history.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleaseExclusionCommandHandler(
    IRepository<DunningExclusion> exclusions,
    ExclusionReader reader,
    DunningHistory history,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReleaseExclusionCommand, ExclusionDto>
{
    /// <inheritdoc/>
    public Task<ExclusionDto> Handle(ReleaseExclusionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExclusionDto> HandleCoreAsync(ReleaseExclusionCommand request, CancellationToken cancellationToken)
    {
        var exclusion = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (exclusion.ReleasedAt is not null)
        {
            throw DebtLegalErrors.ExclusionAlreadyReleased();
        }

        exclusion.ReleasedAt = clock.UtcNow;
        exclusion.ReleasedBy = currentUser.UserId;
        exclusion.ReleaseNote = request.Note.Value;
        exclusions.Update(exclusion);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = exclusion.Type, ["note"] = exclusion.ReleaseNote };
        await history
            .RecordAsync(new DunningHistoryEntry(exclusion.CustomerId, "exclusion_released", "exclusion", exclusion.Id, Level: null, Amount: null, Currency: null, details), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(exclusion, cancellationToken).ConfigureAwait(false);
    }
}
