// <copyright file="GetAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Handles <see cref="GetAuditQuery"/>.</summary>
/// <param name="book">The audits.</param>
public sealed class GetAuditQueryHandler(AuditBook book) : IRequestHandler<GetAuditQuery, AuditDto>
{
    /// <inheritdoc/>
    public Task<AuditDto> Handle(GetAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditDto> HandleCoreAsync(GetAuditQuery request, CancellationToken cancellationToken)
    {

        var audit = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}
