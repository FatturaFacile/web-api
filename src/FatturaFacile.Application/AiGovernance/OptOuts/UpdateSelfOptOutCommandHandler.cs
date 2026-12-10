// <copyright file="UpdateSelfOptOutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Handles <see cref="UpdateSelfOptOutCommand"/>: the objection is registered or withdrawn at once.
/// </summary>
/// <param name="service">The opt-out service.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSelfOptOutCommandHandler(OptOutService service, ICurrentUserService user, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSelfOptOutCommand, OptOutStatusDto>
{
    /// <inheritdoc/>
    public Task<OptOutStatusDto> Handle(UpdateSelfOptOutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OptOutStatusDto> HandleCoreAsync(UpdateSelfOptOutCommand command, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        AiOptOut? active = null;
        if (command.OptedOut == true)
        {
            active = await service.RegisterAsync(OptOutSubjectTypes.User, userId, command.Reason, cancellationToken).ConfigureAwait(false);
        }
        else if (await service.FindActiveAsync(OptOutSubjectTypes.User, userId, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            service.Revoke(existing);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptOutStatusDto.From(active);
    }
}
