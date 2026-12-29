// <copyright file="UpdateMinutesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Handles <see cref="UpdateMinutesCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateMinutesCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMinutes> minutes,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateMinutesCommand, MinutesDto>
{
    /// <inheritdoc/>
    public Task<MinutesDto> Handle(UpdateMinutesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MinutesDto> HandleCoreAsync(UpdateMinutesCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var found = await MinutesRules.RequireAsync(minutes, request.Id, cancellationToken).ConfigureAwait(false);
        MinutesRules.EnsureDraft(found);
        found.Title = request.Title ?? found.Title;
        if (request.Body is not null)
        {
            found.BodyProtected = protector.Protect(request.Body);
        }

        minutes.Update(found);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MinutesRules.ToDto(found, protector);
    }
}
