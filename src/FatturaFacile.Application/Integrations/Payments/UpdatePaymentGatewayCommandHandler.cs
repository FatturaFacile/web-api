// <copyright file="UpdatePaymentGatewayCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="UpdatePaymentGatewayCommand"/>.</summary>
/// <param name="settings">The settings.</param>
/// <param name="reader">The reader.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePaymentGatewayCommandHandler(IRepository<PaymentGatewaySetting> settings, PaymentGatewaySettingsReader reader, IAuditLedger ledger, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePaymentGatewayCommand, PaymentGatewayDto>
{
    /// <inheritdoc/>
    public Task<PaymentGatewayDto> Handle(UpdatePaymentGatewayCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentGatewayDto> HandleCoreAsync(UpdatePaymentGatewayCommand request, CancellationToken cancellationToken)
    {
        var setting = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        var isNew = setting is null;
        setting ??= new PaymentGatewaySetting();
        setting.Provider = request.Provider!;
        if (request.HasCredentials)
        {
            setting.ProtectedCredentials = reader.Protect(request.Credentials);
        }

        if (request.HasAllowedPaymentMethods)
        {
            setting.AllowedPaymentMethods = request.AllowedPaymentMethods is { } methods ? [.. methods.Distinct(StringComparer.Ordinal)] : null;
        }

        if (isNew)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        var after = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["provider"] = setting.Provider,
            ["has_credentials"] = setting.ProtectedCredentials is not null,
            ["credentials_changed"] = request.HasCredentials,
        };
        await ledger.AppendAsync(
            new AppendAuditEntry("MODULE_29_INTEGRATIONS", "INTEGRATIONS_PAYMENT_GATEWAY_SAVED", "payment_gateway_setting", setting.Id.ToString("D"), After: after),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PaymentGatewayDto(setting.Provider, setting.ProtectedCredentials is not null, setting.AllowedPaymentMethods);
    }
}
