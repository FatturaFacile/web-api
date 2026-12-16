// <copyright file="ReceiveVlmCallbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="ReceiveVlmCallbackCommand"/>. The lift is found in every company, the signature of the body is checked with
/// its callback secret (401 when it is wrong, the lift is unknown or switched off), then the payload is validated (422) and applied
/// inside the company of the lift.
/// </summary>
/// <param name="crossTenantDevices">The lifts of every company.</param>
/// <param name="vault">The secrets.</param>
/// <param name="service">The request service.</param>
/// <param name="reader">The presenter.</param>
/// <param name="tenants">The active company.</param>
public sealed class ReceiveVlmCallbackCommandHandler(
    ICrossTenantReader<VlmDevice> crossTenantDevices,
    VlmSecretVault vault,
    VlmRequestService service,
    VlmRequestReader reader,
    ITenantProvider tenants) : IRequestHandler<ReceiveVlmCallbackCommand, VlmRequestDto>
{
    /// <inheritdoc />
    public Task<VlmRequestDto> Handle(ReceiveVlmCallbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RequestValidationException Invalid(IEnumerable<ValidationFailure> failures) =>
        new(failures
            .GroupBy(f => f.PropertyName, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(f => f.ErrorMessage).Distinct(StringComparer.Ordinal)], StringComparer.Ordinal));

    private async Task<VlmRequestDto> HandleCoreAsync(ReceiveVlmCallbackCommand command, CancellationToken cancellationToken)
    {
        var deviceId = command.DeviceId;
        var known = (await crossTenantDevices.ListAsync(d => d.Id == deviceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (known is not { IsActive: true } || !VlmSignature.Verify(command.Body, command.Signature, vault.Open(known.CallbackSecretProtected)))
        {
            throw WmsVlmErrors.InvalidSignature();
        }

        if (known.TenantId is not { } tenantId)
        {
            throw WmsVlmErrors.DeviceNotFound();
        }

        tenants.SetTenant(tenantId);
        var failures = new List<ValidationFailure>();
        var payload = VlmCallbackPayload.Read(command.Body, failures) ?? throw Invalid(failures);
        var device = await service.DeviceAsync(deviceId, cancellationToken).ConfigureAwait(false);
        var record = await service.ReceiveCallbackAsync(device, payload, cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([record], cancellationToken).ConfigureAwait(false))[0];
    }
}
