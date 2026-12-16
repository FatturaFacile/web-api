// <copyright file="VlmDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A vertical lift module (Modula, Kardex, Haenel) that serves a warehouse zone, table "wms_vlm_devices" (Laravel "WmsVlmDevice").
/// Pick tasks of that zone are sent to it as tray requests. The gateway token and the callback secret are kept protected: the
/// entity never sees them in clear.
/// </summary>
public sealed class VlmDevice : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest endpoint.</summary>
    public const int EndpointMaxLength = 255;

    /// <summary>The longest gateway token.</summary>
    public const int AuthTokenMaxLength = 500;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="VlmDevice"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the lift stands in.</param>
    /// <param name="terms">The terms.</param>
    /// <param name="protectedCallbackSecret">The callback secret, protected.</param>
    public VlmDevice(Guid warehouseId, VlmDeviceTerms terms, string protectedCallbackSecret)
    {
        WarehouseId = warehouseId;
        Code = string.Empty;
        Name = string.Empty;
        Vendor = string.Empty;
        Status = WmsVlmDeviceStatuses.Offline;
        CallbackSecretProtected = CatalogText.Required(protectedCallbackSecret, int.MaxValue, nameof(protectedCallbackSecret));
        Change(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="VlmDevice"/> class for the persistence layer.</summary>
    private VlmDevice()
    {
        Code = string.Empty;
        Name = string.Empty;
        Vendor = string.Empty;
        Status = WmsVlmDeviceStatuses.Offline;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse the lift stands in.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the warehouse zone the lift serves.</summary>
    public Guid? WarehouseZoneId { get; private set; }

    /// <summary>Gets the code, unique in the warehouse.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the maker, see <see cref="WmsVlmVendors"/>.</summary>
    public string Vendor { get; private set; }

    /// <summary>Gets the gateway endpoint.</summary>
    public string? EndpointUrl { get; private set; }

    /// <summary>Gets the gateway token, protected.</summary>
    public string? AuthTokenProtected { get; private set; }

    /// <summary>Gets the callback secret, protected.</summary>
    public string? CallbackSecretProtected { get; private set; }

    /// <summary>Gets what the last contact with the gateway said, see <see cref="WmsVlmDeviceStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets a value indicating whether the lift takes requests.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Gets the gateway overrides, a JSON object.</summary>
    public string? SettingsJson { get; private set; }

    /// <summary>Gets when the gateway was last heard.</summary>
    public DateTime? LastSeenAt { get; private set; }

    /// <summary>Gets the last gateway error.</summary>
    public string? LastError { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Replaces the editable values.</summary>
    /// <param name="terms">The terms.</param>
    /// <exception cref="ArgumentOutOfRangeException">The maker is unknown.</exception>
    public void Change(VlmDeviceTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Code = CatalogText.Required(terms.Code, CodeMaxLength, nameof(terms));
        Name = CatalogText.Required(terms.Name, NameMaxLength, nameof(terms));
        Vendor = WmsVlmVendors.All.Contains(terms.Vendor, StringComparer.Ordinal) ? terms.Vendor : throw new ArgumentOutOfRangeException(nameof(terms), terms.Vendor, "Unknown lift maker.");
        EndpointUrl = CatalogText.Optional(terms.EndpointUrl, EndpointMaxLength, nameof(terms));
        WarehouseZoneId = terms.WarehouseZoneId;
        IsActive = terms.IsActive;
        SettingsJson = terms.SettingsJson;
        Notes = CatalogText.Optional(terms.Notes, NotesMaxLength, nameof(terms));
    }

    /// <summary>Replaces the gateway token.</summary>
    /// <param name="protectedToken">The token, protected, or null to remove it.</param>
    public void ReplaceAuthToken(string? protectedToken) => AuthTokenProtected = string.IsNullOrEmpty(protectedToken) ? null : protectedToken;

    /// <summary>Gives the lift a new callback secret; the previous one stops working at once.</summary>
    /// <param name="protectedSecret">The secret, protected.</param>
    public void RotateSecret(string protectedSecret) =>
        CallbackSecretProtected = CatalogText.Required(protectedSecret, int.MaxValue, nameof(protectedSecret));

    /// <summary>Records the result of a check of the gateway.</summary>
    /// <param name="alive">Whether the gateway answered.</param>
    /// <param name="hasOpenRequests">Whether the lift has open requests.</param>
    /// <param name="error">Why it did not answer.</param>
    /// <param name="at">When, in UTC.</param>
    public void RecordPing(bool alive, bool hasOpenRequests, string? error, DateTime at)
    {
        Status = alive ? OnlineStatus(hasOpenRequests) : WmsVlmDeviceStatuses.Offline;
        LastError = error;
        LastSeenAt = alive ? at : LastSeenAt;
    }

    /// <summary>Notes that a request was sent and the lift is working.</summary>
    /// <param name="at">When, in UTC.</param>
    public void MarkBusy(DateTime at)
    {
        Status = WmsVlmDeviceStatuses.Busy;
        LastSeenAt = at;
        LastError = null;
    }

    /// <summary>Notes that the gateway was heard (a callback).</summary>
    /// <param name="at">When, in UTC.</param>
    public void MarkSeen(DateTime at) => LastSeenAt = at;

    /// <summary>Notes a gateway failure.</summary>
    /// <param name="error">What went wrong.</param>
    public void MarkError(string error)
    {
        Status = WmsVlmDeviceStatuses.Error;
        LastError = error;
    }

    /// <summary>Follows the state of the requests after one of them moved.</summary>
    /// <param name="hasOpenRequests">Whether the lift still has open requests.</param>
    /// <param name="failure">The failure of the request that just failed, when it did.</param>
    public void Refresh(bool hasOpenRequests, string? failure)
    {
        if (failure is not null)
        {
            MarkError(failure);
            return;
        }

        Status = OnlineStatus(hasOpenRequests);
    }

    private static string OnlineStatus(bool hasOpenRequests) => hasOpenRequests ? WmsVlmDeviceStatuses.Busy : WmsVlmDeviceStatuses.Idle;
}
