// <copyright file="ChangeOmniThreadStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ChangeOmniThreadStatusCommand"/>.</summary>
/// <param name="rules">The conversation rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeOmniThreadStatusCommandHandler(OmniThreads rules, IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeOmniThreadStatusCommand, OmniThreadDto>
{
    /// <inheritdoc/>
    public Task<OmniThreadDto> Handle(ChangeOmniThreadStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniThreadDto> HandleCoreAsync(ChangeOmniThreadStatusCommand request, CancellationToken cancellationToken)
    {
        var thread = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        thread.Status = request.Status!;
        return await rules.SaveAsync(thread, unitOfWork, cancellationToken).ConfigureAwait(false);
    }
}
