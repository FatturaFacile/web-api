// <copyright file="UpdatePrivacySettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Deadlines;

/// <summary>
/// Handles <see cref="UpdatePrivacySettingsCommand"/>: the period is stored in "tenants.settings.privacy.dsr_deadline_days".
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePrivacySettingsCommandHandler(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePrivacySettingsCommand, PrivacySettingsDto>
{
    /// <inheritdoc/>
    public Task<PrivacySettingsDto> Handle(UpdatePrivacySettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.DsrDeadlineDays!.Value, cancellationToken);
    }

    private async Task<PrivacySettingsDto> HandleCoreAsync(int days, CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        tenant.SetPrivacyDeadlineDays(days);
        tenants.Update(tenant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrivacySettingsDto.For(days);
    }
}
