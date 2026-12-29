// <copyright file="GetMinutesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Handles <see cref="GetMinutesQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="protector">The field protection.</param>
public sealed class GetMinutesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMinutes> minutes,
    ISecretProtector protector)
    : IRequestHandler<GetMinutesQuery, MinutesDto>
{
    /// <inheritdoc/>
    public Task<MinutesDto> Handle(GetMinutesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MinutesDto> HandleCoreAsync(GetMinutesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var found = await MinutesRules.RequireAsync(minutes, request.Id, cancellationToken).ConfigureAwait(false);
        return MinutesRules.ToDto(found, protector);
    }
}
