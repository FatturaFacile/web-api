// <copyright file="VerifyPrivacyRequestIdentityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="VerifyPrivacyRequestIdentityCommand"/>.
/// </summary>
/// <param name="requests">The request operator.</param>
public sealed class VerifyPrivacyRequestIdentityCommandHandler(PrivacyRequestOperator requests)
    : IRequestHandler<VerifyPrivacyRequestIdentityCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(VerifyPrivacyRequestIdentityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return requests.ApplyAsync(
            request.Id,
            "identity_verified",
            request.Note,
            (found, now, actor) => found.VerifyIdentity(request.Method!, actor, now),
            cancellationToken);
    }
}
