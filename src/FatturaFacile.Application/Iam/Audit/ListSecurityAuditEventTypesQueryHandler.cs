// <copyright file="ListSecurityAuditEventTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// Handles <see cref="ListSecurityAuditEventTypesQuery"/>.
/// </summary>
public sealed class ListSecurityAuditEventTypesQueryHandler : IRequestHandler<ListSecurityAuditEventTypesQuery, IReadOnlyList<SecurityAuditEventTypeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SecurityAuditEventTypeDto>> Handle(ListSecurityAuditEventTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<SecurityAuditEventTypeDto> types =
        [
            .. SecurityAuditEvents.All.Select(e => new SecurityAuditEventTypeDto(e, SecurityAuditEvents.CategoryOf(e), "security_audit.events." + e)),
        ];
        return Task.FromResult(types);
    }
}
