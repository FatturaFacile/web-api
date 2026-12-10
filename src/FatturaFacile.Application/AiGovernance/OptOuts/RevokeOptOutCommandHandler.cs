// <copyright file="RevokeOptOutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Handles <see cref="RevokeOptOutCommand"/>: an objection that was already withdrawn keeps its first withdrawal.
/// </summary>
/// <param name="service">The opt-out service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeOptOutCommandHandler(OptOutService service, IUnitOfWork unitOfWork) : IRequestHandler<RevokeOptOutCommand, OptOutDto>
{
    /// <inheritdoc/>
    public Task<OptOutDto> Handle(RevokeOptOutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<OptOutDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var optOut = await service.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        service.Revoke(optOut);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptOutDto.From(optOut);
    }
}
