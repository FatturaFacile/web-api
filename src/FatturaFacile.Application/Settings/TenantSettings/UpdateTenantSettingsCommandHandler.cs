// <copyright file="UpdateTenantSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// Handles <see cref="UpdateTenantSettingsCommand"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="accounting">The posted accounting data check.</param>
/// <param name="translator">The translator of the country lock message.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateTenantSettingsCommandHandler(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IPostedAccountingChecker accounting,
    ITranslator translator,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateTenantSettingsCommand, TenantSettingsDto>
{
    /// <inheritdoc/>
    public Task<TenantSettingsDto> Handle(UpdateTenantSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyProfile(Tenant tenant, UpdateTenantSettingsCommand command)
    {
        if (command.Name.Value is not null || command.LegalName.Value is not null)
        {
            tenant.Rename(command.Name.Value ?? tenant.Name, command.LegalName.Value ?? tenant.LegalName);
        }

        if (command.FiscalCode.HasValue || command.VatNumber.HasValue || command.UidNumber.HasValue)
        {
            tenant.SetFiscalIdentifiers(
                command.FiscalCode.Or(tenant.FiscalCode),
                command.VatNumber.Or(tenant.VatNumber),
                command.UidNumber.Or(tenant.UidNumber));
        }

        if (command.DefaultCurrency.Value is not null)
        {
            tenant.ChangeDefaultCurrency(command.DefaultCurrency.Value);
        }

        if (command.Iban.HasValue)
        {
            tenant.ChangeIban(command.Iban.Value);
        }

        if (command.QrIban.HasValue)
        {
            tenant.ChangeQrIban(command.QrIban.Value);
        }

        if (command.QrrPrefix.HasValue)
        {
            tenant.ChangeQrrPrefix(command.QrrPrefix.Value);
        }

        if (command.DefaultReferenceType.Value is not null)
        {
            tenant.ChangeDefaultReferenceType(command.DefaultReferenceType.Value);
        }

        if (command.QrBillPerforation.Value is not null)
        {
            tenant.ChangeQrBillPerforation(command.QrBillPerforation.Value);
        }

        ApplyIdentifiers(tenant, command);
    }

    private static void ApplyIdentifiers(Tenant tenant, UpdateTenantSettingsCommand command)
    {
        if (command.SdiCode.HasValue)
        {
            tenant.ChangeSdiCode(command.SdiCode.Value);
        }

        if (command.PecEmail.HasValue)
        {
            tenant.ChangePecEmail(command.PecEmail.Value);
        }

        if (command.CustomsApprovedExporterNumber.HasValue)
        {
            tenant.ChangeCustomsApprovedExporterNumber(command.CustomsApprovedExporterNumber.Value);
        }

        if (command.RexExporterNumber.HasValue)
        {
            tenant.ChangeRexExporterNumber(command.RexExporterNumber.Value);
        }

        if (command.EoriNumber.HasValue)
        {
            tenant.ChangeEoriNumber(command.EoriNumber.Value);
        }

        if (command.Settings.HasValue)
        {
            tenant.MergeSettings(command.Settings.Value ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal));
        }
    }

    private async Task<TenantSettingsDto> HandleCoreAsync(UpdateTenantSettingsCommand command, CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);

        var newCountry = command.Country.Value;
        if (newCountry is not null && !string.Equals(newCountry, tenant.Country, StringComparison.Ordinal))
        {
            if (await accounting.HasPostedAccountingDataAsync(cancellationToken).ConfigureAwait(false))
            {
                var message = await translator.TranslateAsync("validation.tenant_country_locked", cancellationToken: cancellationToken).ConfigureAwait(false);
                throw RequestValidationException.ForField("country", message ?? "The country cannot be changed once invoices or journal entries exist.");
            }

            tenant.ChangeCountry(newCountry);
        }

        ApplyProfile(tenant, command);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TenantSettingsDto>(tenant);
    }
}
