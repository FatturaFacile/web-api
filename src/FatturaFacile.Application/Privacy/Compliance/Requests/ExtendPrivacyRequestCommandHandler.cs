// <copyright file="ExtendPrivacyRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="ExtendPrivacyRequestCommand"/>.
/// </summary>
/// <param name="requests">The request operator.</param>
public sealed class ExtendPrivacyRequestCommandHandler(PrivacyRequestOperator requests)
    : IRequestHandler<ExtendPrivacyRequestCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(ExtendPrivacyRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return requests.ApplyAsync(request.Id, "extended", request.Reason, (found, _, _) => found.Extend(request.Days!.Value, request.Reason!), cancellationToken);
    }
}
