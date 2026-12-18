// <copyright file="ReopenTimeClosingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="ReopenTimeClosingCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="closings">The closings.</param>
/// <param name="audit">The history of the closings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ReopenTimeClosingCommandHandler(
    TimeActors actors,
    IRepository<TimePeriodClosing> closings,
    TimeClosingAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<ReopenTimeClosingCommand, TimeClosingDto>
{
    /// <inheritdoc/>
    public Task<TimeClosingDto> Handle(ReopenTimeClosingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeClosingDto> HandleCoreAsync(ReopenTimeClosingCommand request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var closing = await closings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TimeRulesErrors.ClosingNotFound();
        if (!closing.IsClosed)
        {
            throw TimeRulesErrors.ClosingNotClosed();
        }

        var reason = request.Reason.Value!;
        closing.Status = TimePeriodClosing.StatusReopened;
        closing.ReopenedAt = clock.GetUtcNow().UtcDateTime;
        closing.ReopenedByUserId = actor;
        closing.ReopenReason = reason;
        closing.ReopenCount++;
        closings.Update(closing);
        await audit.ReopenedAsync(closing, reason, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeClosingDto>(closing);
    }
}
