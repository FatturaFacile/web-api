// <copyright file="StartPrivacyRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="StartPrivacyRequestCommand"/>.
/// </summary>
/// <param name="requests">The request operator.</param>
public sealed class StartPrivacyRequestCommandHandler(PrivacyRequestOperator requests)
    : IRequestHandler<StartPrivacyRequestCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(StartPrivacyRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return requests.ApplyAsync(request.Id, "started", note: null, (found, now, _) => found.Start(now), cancellationToken);
    }
}
