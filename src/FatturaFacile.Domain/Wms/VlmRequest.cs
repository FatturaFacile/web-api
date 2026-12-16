// <copyright file="VlmRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A request sent to a vertical lift module (a pick, a put-away or a count of a tray), table "wms_vlm_requests" (Laravel
/// "WmsVlmRequest"). Once the request reached an end state (completed, failed, cancelled) it only leaves it through a retry.
/// </summary>
public sealed class VlmRequest : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest tray or position code.</summary>
    public const int CodeMaxLength = 60;

    /// <summary>The longest correlation id.</summary>
    public const int CorrelationIdMaxLength = 36;

    /// <summary>The longest reference the gateway gives.</summary>
    public const int ExternalReferenceMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="VlmRequest"/> class.
    /// </summary>
    /// <param name="vlmDeviceId">The lift.</param>
    /// <param name="correlationId">The id the gateway quotes back in its callback.</param>
    /// <param name="requestType">What the lift is asked to do, see <see cref="WmsVlmRequestTypes"/>.</param>
    /// <param name="trayCode">The tray.</param>
    /// <param name="bay">The bay of the lift.</param>
    public VlmRequest(Guid vlmDeviceId, string correlationId, string requestType, string trayCode, int bay)
    {
        VlmDeviceId = vlmDeviceId;
        CorrelationId = correlationId;
        RequestType = requestType;
        TrayCode = trayCode;
        Bay = bay;
        Status = WmsVlmRequestStatuses.Queued;
    }

    /// <summary>Initializes a new instance of the <see cref="VlmRequest"/> class for the persistence layer.</summary>
    private VlmRequest()
    {
        CorrelationId = string.Empty;
        RequestType = WmsVlmRequestTypes.Pick;
        TrayCode = string.Empty;
        Status = WmsVlmRequestStatuses.Queued;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the lift.</summary>
    public Guid VlmDeviceId { get; }

    /// <summary>Gets the id the gateway quotes back in its callback.</summary>
    public string CorrelationId { get; }

    /// <summary>Gets what the lift is asked to do.</summary>
    public string RequestType { get; }

    /// <summary>Gets the status, see <see cref="WmsVlmRequestStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the tray.</summary>
    public string TrayCode { get; }

    /// <summary>Gets the bay of the lift.</summary>
    public int Bay { get; }

    /// <summary>Gets the position inside the tray.</summary>
    public string? PositionCode { get; private set; }

    /// <summary>Gets the stock item.</summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; private set; }

    /// <summary>Gets the quantity asked.</summary>
    public decimal? Quantity { get; private set; }

    /// <summary>Gets the quantity the operator handled at the bay.</summary>
    public decimal? QuantityConfirmed { get; private set; }

    /// <summary>Gets the pick task the request serves.</summary>
    public Guid? PickingTaskId { get; private set; }

    /// <summary>Gets the pick stop the request serves.</summary>
    public Guid? PickingTaskLineId { get; private set; }

    /// <summary>Gets the reference the gateway gave to the request.</summary>
    public string? ExternalReference { get; private set; }

    /// <summary>Gets what the gateway needs to know about the goods (SKU, lot), a JSON object.</summary>
    public string? PayloadJson { get; private set; }

    /// <summary>Gets the last answer of the gateway, a JSON object.</summary>
    public string? ResponseJson { get; private set; }

    /// <summary>Gets how many times the request was sent.</summary>
    public int Attempts { get; private set; }

    /// <summary>Gets why the request failed.</summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>Gets the user who made the request.</summary>
    public Guid? RequestedBy { get; private set; }

    /// <summary>Gets when the gateway accepted the request.</summary>
    public DateTime? DispatchedAt { get; private set; }

    /// <summary>Gets when the request reached an end state.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Fills in the goods and the origin of the request.</summary>
    /// <param name="details">The details.</param>
    public void Describe(VlmRequestDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        PositionCode = details.PositionCode;
        StockItemId = details.StockItemId;
        LotId = details.LotId;
        Quantity = details.Quantity;
        PickingTaskId = details.PickingTaskId;
        PickingTaskLineId = details.PickingTaskLineId;
        PayloadJson = details.PayloadJson;
        RequestedBy = details.RequestedBy;
    }

    /// <summary>Counts one more attempt to send the request.</summary>
    public void CountAttempt() => Attempts++;

    /// <summary>Keeps the answer of a gateway that refused the request.</summary>
    /// <param name="responseJson">The answer.</param>
    public void KeepResponse(string? responseJson) => ResponseJson = responseJson;

    /// <summary>Notes that the gateway accepted the request.</summary>
    /// <param name="externalReference">The reference the gateway gave.</param>
    /// <param name="responseJson">The answer of the gateway.</param>
    /// <param name="at">When, in UTC.</param>
    public void Dispatch(string? externalReference, string? responseJson, DateTime at)
    {
        Status = WmsVlmRequestStatuses.Dispatched;
        ExternalReference = externalReference is { Length: > ExternalReferenceMaxLength } ? externalReference[..ExternalReferenceMaxLength] : externalReference;
        ResponseJson = responseJson;
        ErrorMessage = null;
        DispatchedAt = at;
    }

    /// <summary>Puts a failed request back in the queue to send it again.</summary>
    /// <exception cref="InvalidOperationException">The request did not fail.</exception>
    public void Requeue()
    {
        if (!string.Equals(Status, WmsVlmRequestStatuses.Failed, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a failed request can be sent again.");
        }

        Status = WmsVlmRequestStatuses.Queued;
        ErrorMessage = null;
        CompletedAt = null;
    }

    /// <summary>
    /// Moves the request to a new status. An end state is final, so applying anything to a closed request changes nothing.
    /// </summary>
    /// <param name="status">The new status.</param>
    /// <param name="quantity">The quantity the operator handled, when the gateway tells.</param>
    /// <param name="error">What the gateway said went wrong.</param>
    /// <param name="fallbackError">The text kept when a request fails without a reason.</param>
    /// <param name="responseJson">The answer or callback of the gateway; the previous one is kept when null.</param>
    /// <param name="at">When, in UTC.</param>
    /// <returns>True when the request changed; false when it was already closed.</returns>
    public bool Apply(string status, decimal? quantity, string? error, string fallbackError, string? responseJson, DateTime at)
    {
        if (WmsVlmRequestStatuses.IsTerminal(Status))
        {
            return false;
        }

        Status = status;
        QuantityConfirmed = string.Equals(status, WmsVlmRequestStatuses.Completed, StringComparison.Ordinal) ? quantity ?? Quantity : QuantityConfirmed;
        ErrorMessage = string.Equals(status, WmsVlmRequestStatuses.Failed, StringComparison.Ordinal) ? error ?? fallbackError : null;
        ResponseJson = responseJson ?? ResponseJson;
        CompletedAt = WmsVlmRequestStatuses.IsTerminal(status) ? at : null;
        return true;
    }
}
