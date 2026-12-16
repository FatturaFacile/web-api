// <copyright file="VlmRequestService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// Requests to a lift (Laravel "VlmRequestService"): a pick, put-away or inventory request is stored, sent to the gateway of the
/// device and then followed to its end by polling or by the callback of the gateway. A gateway failure on a send is kept on the
/// request (status failed), not thrown; a request that reached an end state never changes again, so a repeated callback is harmless.
/// </summary>
/// <param name="requests">The requests.</param>
/// <param name="devices">The lifts.</param>
/// <param name="payloads">The reader of the goods of a request.</param>
/// <param name="gateway">The transport to the gateways.</param>
/// <param name="vault">The secrets.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VlmRequestService(
    IRepository<VlmRequest> requests,
    IRepository<VlmDevice> devices,
    VlmPayloadReader payloads,
    IVlmGateway gateway,
    VlmSecretVault vault,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Loads a lift of the company.</summary>
    /// <param name="deviceId">The lift to load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded lift.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The lift does not exist.</exception>
    public async Task<VlmDevice> DeviceAsync(Guid deviceId, CancellationToken cancellationToken) =>
        await devices.GetByIdAsync(deviceId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.DeviceNotFound();

    /// <summary>Loads a request of the company.</summary>
    /// <param name="requestId">The request to load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded request.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The request does not exist.</exception>
    public async Task<VlmRequest> RequestAsync(Guid requestId, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(requestId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.RequestNotFound();

    /// <summary>Stores a request for the lift and sends it.</summary>
    /// <param name="device">The lift.</param>
    /// <param name="data">What the request asks for.</param>
    /// <param name="userId">The user who makes the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request, sent or failed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The lift is switched off.</exception>
    public Task<VlmRequest> SubmitAsync(VlmDevice device, VlmSubmission data, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(data);
        return SubmitCoreAsync(device, data, userId, cancellationToken);
    }

    /// <summary>Sends a failed request again.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the request is sent or failed again.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The request did not fail.</exception>
    public Task RetryAsync(VlmRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RetryCoreAsync(request, cancellationToken);
    }

    /// <summary>Reads the state of a request from the gateway and applies it.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the state is applied.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The gateway cannot be reached.</exception>
    public Task PollAsync(VlmRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PollCoreAsync(request, cancellationToken);
    }

    /// <summary>Withdraws an open request at the gateway and closes it here.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the request is closed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The request is closed, or the gateway refused.</exception>
    public Task CancelAsync(VlmRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CancelCoreAsync(request, cancellationToken);
    }

    /// <summary>Applies what the gateway told about a request (a callback).</summary>
    /// <param name="device">The lift that called.</param>
    /// <param name="payload">What the gateway reported.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The lift has no such request.</exception>
    public Task<VlmRequest> ReceiveCallbackAsync(VlmDevice device, VlmCallbackPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(payload);
        return ReceiveCallbackCoreAsync(device, payload, cancellationToken);
    }

    /// <summary>Reads the stored gateway token of a lift in clear, for the call only.</summary>
    /// <param name="device">The lift.</param>
    /// <returns>The gateway as the transport sees it.</returns>
    public VlmGatewayTarget TargetOf(VlmDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        return new VlmGatewayTarget(device.Id, device.Vendor, device.EndpointUrl, vault.Open(device.AuthTokenProtected), device.SettingsJson);
    }

    private async Task<VlmRequest> SubmitCoreAsync(VlmDevice device, VlmSubmission data, Guid? userId, CancellationToken cancellationToken)
    {
        if (!device.IsActive)
        {
            throw WmsVlmErrors.DeviceInactive();
        }

        var request = new VlmRequest(device.Id, Guid.NewGuid().ToString("D"), data.RequestType, data.TrayCode, data.Bay ?? 1);
        request.Describe(new VlmRequestDetails
        {
            PositionCode = data.PositionCode,
            StockItemId = data.StockItemId,
            LotId = data.LotId,
            Quantity = data.Quantity,
            PickingTaskId = data.PickingTaskId,
            PickingTaskLineId = data.PickingTaskLineId,
            PayloadJson = await payloads.ReadAsync(data.StockItemId, data.LotId, cancellationToken).ConfigureAwait(false),
            RequestedBy = userId,
        });
        request.AssignTenant(device.TenantId);
        await requests.AddAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await SendAsync(request, device, cancellationToken).ConfigureAwait(false);
        return request;
    }

    private async Task RetryCoreAsync(VlmRequest request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Status, WmsVlmRequestStatuses.Failed, StringComparison.Ordinal))
        {
            throw WmsVlmErrors.NotRetryable(request.Status);
        }

        request.Requeue();
        await SendAsync(request, await DeviceAsync(request.VlmDeviceId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task PollCoreAsync(VlmRequest request, CancellationToken cancellationToken)
    {
        if (WmsVlmRequestStatuses.IsTerminal(request.Status) || request.ExternalReference is null)
        {
            return;
        }

        var device = await DeviceAsync(request.VlmDeviceId, cancellationToken).ConfigureAwait(false);
        VlmStatusResult state;
        try
        {
            state = await gateway.StatusAsync(CallOf(device, request), cancellationToken).ConfigureAwait(false);
        }
        catch (VlmGatewayException exception)
        {
            device.MarkError(exception.Message);
            devices.Update(device);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw WmsVlmErrors.GatewayFailure(exception.Message);
        }

        await ApplyAsync(request, device, new VlmOutcome(state.Status, state.Quantity, state.Error, state.ResponseJson, GatewayFailed: false), cancellationToken).ConfigureAwait(false);
    }

    private async Task CancelCoreAsync(VlmRequest request, CancellationToken cancellationToken)
    {
        if (WmsVlmRequestStatuses.IsTerminal(request.Status))
        {
            throw WmsVlmErrors.AlreadyClosed(request.Status);
        }

        var device = await DeviceAsync(request.VlmDeviceId, cancellationToken).ConfigureAwait(false);
        if (request.ExternalReference is not null)
        {
            bool withdrawn;
            try
            {
                withdrawn = await gateway.CancelAsync(CallOf(device, request), cancellationToken).ConfigureAwait(false);
            }
            catch (VlmGatewayException exception)
            {
                throw WmsVlmErrors.GatewayFailure(exception.Message);
            }

            if (!withdrawn)
            {
                throw WmsVlmErrors.CancelRefused();
            }
        }

        await ApplyAsync(request, device, new VlmOutcome(WmsVlmRequestStatuses.Cancelled, Quantity: null, Error: null, ResponseJson: null, GatewayFailed: false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<VlmRequest> ReceiveCallbackCoreAsync(VlmDevice device, VlmCallbackPayload payload, CancellationToken cancellationToken)
    {
        var deviceId = device.Id;
        var correlation = payload.CorrelationId;
        var request = (await requests.ListAsync(r => r.VlmDeviceId == deviceId && r.CorrelationId == correlation, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw WmsVlmErrors.RequestNotFound();
        device.MarkSeen(clock.UtcNow);
        await ApplyAsync(request, device, new VlmOutcome(payload.Status, payload.Quantity, payload.Error, payload.RawJson, GatewayFailed: false), cancellationToken).ConfigureAwait(false);
        return request;
    }

    private async Task SendAsync(VlmRequest request, VlmDevice device, CancellationToken cancellationToken)
    {
        request.CountAttempt();
        VlmDispatchResult result;
        try
        {
            result = await gateway.DispatchAsync(CallOf(device, request), cancellationToken).ConfigureAwait(false);
        }
        catch (VlmGatewayException exception)
        {
            await ApplyAsync(request, device, new VlmOutcome(WmsVlmRequestStatuses.Failed, Quantity: null, exception.Message, ResponseJson: null, GatewayFailed: true), cancellationToken).ConfigureAwait(false);
            return;
        }

        if (!result.Accepted)
        {
            await ApplyAsync(request, device, new VlmOutcome(WmsVlmRequestStatuses.Failed, Quantity: null, result.Error, result.ResponseJson, GatewayFailed: true), cancellationToken).ConfigureAwait(false);
            return;
        }

        var now = clock.UtcNow;
        request.Dispatch(result.ExternalReference, result.ResponseJson, now);
        device.MarkBusy(now);
        requests.Update(request);
        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ApplyAsync(VlmRequest request, VlmDevice device, VlmOutcome outcome, CancellationToken cancellationToken)
    {
        if (request.Apply(outcome.Status, outcome.Quantity, outcome.Error, WmsVlmErrors.GatewayFailedText, outcome.ResponseJson, clock.UtcNow))
        {
            var id = request.Id;
            var deviceId = device.Id;
            var open = WmsVlmRequestStatuses.Open.ToArray();
            var hasOpen = !WmsVlmRequestStatuses.IsTerminal(request.Status)
                || await requests.AnyAsync(r => r.VlmDeviceId == deviceId && r.Id != id && open.Contains(r.Status), cancellationToken).ConfigureAwait(false);
            device.Refresh(hasOpen, outcome.GatewayFailed ? request.ErrorMessage : null);
            requests.Update(request);
        }

        devices.Update(device);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private VlmGatewayCall CallOf(VlmDevice device, VlmRequest request) =>
        new(
            TargetOf(device),
            request.CorrelationId,
            request.RequestType,
            request.TrayCode,
            request.Bay,
            request.PositionCode,
            request.Quantity,
            request.PayloadJson,
            request.ExternalReference,
            request.Status,
            VlmCallbackRoute.PathOf(device.Id));
}
