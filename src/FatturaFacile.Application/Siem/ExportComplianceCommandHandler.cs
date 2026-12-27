// <copyright file="ExportComplianceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="ExportComplianceCommand"/>.</summary>
/// <param name="tenants">The tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="builder">The package builder.</param>
/// <param name="journal">The journal.</param>
public sealed class ExportComplianceCommandHandler(
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    CompliancePackageBuilder builder,
    PersonalDataJournal journal)
    : IRequestHandler<ExportComplianceCommand, CompliancePackageDto>
{
    /// <inheritdoc/>
    public Task<CompliancePackageDto> Handle(ExportComplianceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CompliancePackageDto> HandleCoreAsync(ExportComplianceCommand request, CancellationToken cancellationToken)
    {
        var tenant = SiemScope.Tenant(tenants);
        var actor = SiemScope.Actor(currentUser);
        var package = await builder.BuildAsync(tenant, request, cancellationToken).ConfigureAwait(false);
        _ = await journal.RecordAsync(tenant, actor, ("SysAdminAccessLogPackage", null), DataAccessActions.Export, cancellationToken).ConfigureAwait(false);
        return package;
    }
}
