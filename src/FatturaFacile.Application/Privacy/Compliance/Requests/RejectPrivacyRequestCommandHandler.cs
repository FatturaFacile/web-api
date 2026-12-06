// <copyright file="RejectPrivacyRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="RejectPrivacyRequestCommand"/>.
/// </summary>
/// <param name="requests">The request operator.</param>
public sealed class RejectPrivacyRequestCommandHandler(PrivacyRequestOperator requests)
    : IRequestHandler<RejectPrivacyRequestCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(RejectPrivacyRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return requests.ApplyAsync(request.Id, "rejected", request.Reason, (found, now, _) => found.Reject(request.Reason!, now), cancellationToken);
    }
}
