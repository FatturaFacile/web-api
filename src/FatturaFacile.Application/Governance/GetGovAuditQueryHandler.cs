// <copyright file="GetGovAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovAuditQuery"/>.</summary>
/// <param name="rules">The audit rules.</param>
public sealed class GetGovAuditQueryHandler(GovernanceAudits rules) : IRequestHandler<GetGovAuditQuery, GovAuditDto>
{
    /// <inheritdoc/>
    public Task<GovAuditDto> Handle(GetGovAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovAuditDto> HandleCoreAsync(GetGovAuditQuery request, CancellationToken cancellationToken)
    {
        var audit = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(audit, cancellationToken).ConfigureAwait(false);
    }
}
