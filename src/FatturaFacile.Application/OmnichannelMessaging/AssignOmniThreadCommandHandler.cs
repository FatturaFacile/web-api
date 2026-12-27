// <copyright file="AssignOmniThreadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="AssignOmniThreadCommand"/>.</summary>
/// <param name="rules">The conversation rules.</param>
/// <param name="operators">The operators.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignOmniThreadCommandHandler(OmniThreads rules, OmniOperators operators, IUnitOfWork unitOfWork)
    : IRequestHandler<AssignOmniThreadCommand, OmniThreadDto>
{
    /// <inheritdoc/>
    public Task<OmniThreadDto> Handle(AssignOmniThreadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniThreadDto> HandleCoreAsync(AssignOmniThreadCommand request, CancellationToken cancellationToken)
    {
        var thread = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var userId = request.Input.UserId;
        if (userId is not null && !(await operators.ListAsync(cancellationToken).ConfigureAwait(false)).Any(o => o.Id == userId))
        {
            throw OmniErrors.UnknownAssignee();
        }

        thread.AssignedUserId = userId;
        return await rules.SaveAsync(thread, unitOfWork, cancellationToken).ConfigureAwait(false);
    }
}
