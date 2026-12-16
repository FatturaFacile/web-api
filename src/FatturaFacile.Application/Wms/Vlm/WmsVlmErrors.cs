// <copyright file="WmsVlmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// The errors of the vertical lift bridge: every code is the key "problems.&lt;code&gt;" of the translations (Laravel
/// "wms_vlm.errors").
/// </summary>
public static class WmsVlmErrors
{
    /// <summary>The error code "wms_vlm_device_not_found".</summary>
    public const string DeviceNotFoundCode = "wms_vlm_device_not_found";

    /// <summary>The error code "wms_vlm_request_not_found".</summary>
    public const string RequestNotFoundCode = "wms_vlm_request_not_found";

    /// <summary>The error code "wms_vlm_device_inactive".</summary>
    public const string DeviceInactiveCode = "wms_vlm_device_inactive";

    /// <summary>The error code "wms_vlm_device_in_use".</summary>
    public const string DeviceInUseCode = "wms_vlm_device_in_use";

    /// <summary>The error code "wms_vlm_not_retryable".</summary>
    public const string NotRetryableCode = "wms_vlm_not_retryable";

    /// <summary>The error code "wms_vlm_already_closed".</summary>
    public const string AlreadyClosedCode = "wms_vlm_already_closed";

    /// <summary>The error code "wms_vlm_cancel_refused".</summary>
    public const string CancelRefusedCode = "wms_vlm_cancel_refused";

    /// <summary>The error code "wms_vlm_gateway_failure".</summary>
    public const string GatewayFailureCode = "wms_vlm_gateway_failure";

    /// <summary>The error code "wms_vlm_invalid_signature".</summary>
    public const string InvalidSignatureCode = "wms_vlm_invalid_signature";

    /// <summary>The text kept on the device when its gateway does not answer.</summary>
    public const string GatewaySilentText = "The gateway of the lift did not answer.";

    /// <summary>The text kept on a request that failed without a reason.</summary>
    public const string GatewayFailedText = "The lift reported a failure.";

    /// <summary>Gets the error of a lift that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException DeviceNotFound() => new(DeviceNotFoundCode, "The vertical lift does not exist.", parameters: null);

    /// <summary>Gets the error of a lift request that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException RequestNotFound() => new(RequestNotFoundCode, "The lift request does not exist.", parameters: null);

    /// <summary>Gets the error of a request sent to a lift that is switched off.</summary>
    /// <returns>The violation (HTTP 422).</returns>
    public static BusinessRuleViolationException DeviceInactive() => new(DeviceInactiveCode, "The lift is switched off: no request can be sent to it.");

    /// <summary>Gets the error of a lift that cannot be deleted because it has open requests.</summary>
    /// <returns>The violation (HTTP 422).</returns>
    public static BusinessRuleViolationException DeviceInUse() => new(DeviceInUseCode, "The lift still has open requests: wait for them or cancel them first.");

    /// <summary>Gets the error of a request that cannot be sent again.</summary>
    /// <param name="status">The status of the request.</param>
    /// <returns>The violation (HTTP 422).</returns>
    public static BusinessRuleViolationException NotRetryable(string status) =>
        new(NotRetryableCode, "A request that is " + status + " cannot be sent again: only a failed one can.", Parameters("status", status));

    /// <summary>Gets the error of a request that is already closed.</summary>
    /// <param name="status">The status of the request.</param>
    /// <returns>The violation (HTTP 422).</returns>
    public static BusinessRuleViolationException AlreadyClosed(string status) =>
        new(AlreadyClosedCode, "The request is already " + status + ".", Parameters("status", status));

    /// <summary>Gets the error of a gateway that refused to withdraw a request.</summary>
    /// <returns>The violation (HTTP 422).</returns>
    public static BusinessRuleViolationException CancelRefused() => new(CancelRefusedCode, "The gateway of the lift refused to withdraw the request.");

    /// <summary>Gets the error of a gateway that could not be reached.</summary>
    /// <param name="reason">What the transport said.</param>
    /// <returns>The violation (HTTP 422).</returns>
    public static BusinessRuleViolationException GatewayFailure(string reason) =>
        new(GatewayFailureCode, "The gateway of the lift failed: " + reason, Parameters("reason", reason));

    /// <summary>Gets the error of a callback whose signature is not the one of its device.</summary>
    /// <returns>The exception (HTTP 401).</returns>
    public static UnauthenticatedException InvalidSignature() => new(InvalidSignatureCode, "The callback signature is invalid.");

    private static Dictionary<string, object?> Parameters(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
