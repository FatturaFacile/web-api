// <copyright file="CreateTimeBadgeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="CreateTimeBadgeCommand"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="badges">The badges.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateTimeBadgeCommandHandler(TimeActors actors, IRepository<TimeBadge> badges, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateTimeBadgeCommand, TimeBadgeDto>
{
    /// <inheritdoc/>
    public Task<TimeBadgeDto> Handle(CreateTimeBadgeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBadgeDto> HandleCoreAsync(CreateTimeBadgeCommand request, CancellationToken cancellationToken)
    {
        var userId = request.EmployeeId.Value!.Value;
        await actors.EnsureMemberAsync(userId, cancellationToken).ConfigureAwait(false);
        var code = request.BadgeCode.Value!;
        if (await badges.AnyAsync(x => x.BadgeCode == code, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.BadgeCodeExists();
        }

        var badge = new TimeBadge { UserId = userId, BadgeCode = code, IsActive = request.IsActive.Or(fallback: null) ?? true };
        await badges.AddAsync(badge, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeBadgeDto>(badge);
    }
}
