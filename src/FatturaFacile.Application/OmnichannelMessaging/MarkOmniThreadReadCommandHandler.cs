// <copyright file="MarkOmniThreadReadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="MarkOmniThreadReadCommand"/>.</summary>
/// <param name="rules">The conversation rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkOmniThreadReadCommandHandler(OmniThreads rules, IUnitOfWork unitOfWork)
    : IRequestHandler<MarkOmniThreadReadCommand, OmniThreadDto>
{
    /// <inheritdoc/>
    public Task<OmniThreadDto> Handle(MarkOmniThreadReadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniThreadDto> HandleCoreAsync(MarkOmniThreadReadCommand request, CancellationToken cancellationToken)
    {
        var thread = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        thread.UnreadCount = 0;
        return await rules.SaveAsync(thread, unitOfWork, cancellationToken).ConfigureAwait(false);
    }
}
