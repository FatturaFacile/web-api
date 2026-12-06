// <copyright file="GetTwoFactorStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="GetTwoFactorStatusQuery"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="reader">The status reader.</param>
public sealed class GetTwoFactorStatusQueryHandler(ICurrentUserService currentUser, TwoFactorStatusReader reader)
    : IRequestHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto>
{
    /// <inheritdoc/>
    public Task<TwoFactorStatusDto> Handle(GetTwoFactorStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.ReadAsync(currentUser.UserId ?? throw new UnauthenticatedException(), cancellationToken);
    }
}
