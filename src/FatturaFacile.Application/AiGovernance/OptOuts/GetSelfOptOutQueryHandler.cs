// <copyright file="GetSelfOptOutQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.AiGovernance;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Handles <see cref="GetSelfOptOutQuery"/>.
/// </summary>
/// <param name="service">The opt-out service.</param>
/// <param name="user">The signed-in user.</param>
public sealed class GetSelfOptOutQueryHandler(OptOutService service, ICurrentUserService user) : IRequestHandler<GetSelfOptOutQuery, OptOutStatusDto>
{
    /// <inheritdoc/>
    public Task<OptOutStatusDto> Handle(GetSelfOptOutQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<OptOutStatusDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        return OptOutStatusDto.From(await service.FindActiveAsync(OptOutSubjectTypes.User, userId, cancellationToken).ConfigureAwait(false));
    }
}
