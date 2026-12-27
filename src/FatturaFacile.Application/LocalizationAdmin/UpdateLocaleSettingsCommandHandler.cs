// <copyright file="UpdateLocaleSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="UpdateLocaleSettingsCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="tenants">The companies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateLocaleSettingsCommandHandler(LocalizationAccess access, IRepository<Tenant> tenants, IUnitOfWork unitOfWork) : IRequestHandler<UpdateLocaleSettingsCommand, LocaleSettingsDto>
{
    /// <inheritdoc/>
    public Task<LocaleSettingsDto> Handle(UpdateLocaleSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LocaleSettingsDto> HandleCoreAsync(UpdateLocaleSettingsCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var id = access.GetTenantId();
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("Tenant", id);
        var settings = new LocaleSettings(request.ActiveLocales!, request.DefaultLocale!, request.NumberFormat, request.DateFormat);
        tenant.ChangeLocaleSettings(settings);
        tenants.Update(tenant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return LocaleSettingsDto.From(settings);
    }
}
