// <copyright file="SdiOutboundLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// One exchange with the SDI channel ("ei_outbound_logs").
/// </summary>
/// <param name="invoiceId">The invoice.</param>
/// <param name="provider">The channel.</param>
/// <param name="status">"success" or "failed".</param>
public sealed class SdiOutboundLog(Guid? invoiceId, string provider, string status) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a successful exchange.</summary>
    public const string Success = "success";

    /// <summary>The status of a failed exchange.</summary>
    public const string Failed = "failed";

    /// <summary>The send action.</summary>
    public const string SendAction = "send";

    /// <summary>The maximum length of the stored error.</summary>
    public const int ErrorMaxLength = 1000;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; } = invoiceId;

    /// <summary>Gets the channel.</summary>
    public string Provider { get; } = provider;

    /// <summary>Gets the action.</summary>
    public string Action { get; } = SendAction;

    /// <summary>Gets the status.</summary>
    public string Status { get; } = status;

    /// <summary>Gets the identifier of the transmission.</summary>
    public string? SdiUuid { get; private set; }

    /// <summary>Gets the file name.</summary>
    public string? FileName { get; private set; }

    /// <summary>Gets the answer of the channel as JSON.</summary>
    public string? Response { get; private set; }

    /// <summary>Gets the error.</summary>
    public string? Error { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the details of the exchange.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="sdiUuid">The identifier of the transmission.</param>
    /// <param name="response">The answer as JSON.</param>
    /// <param name="error">The error, cut to <see cref="ErrorMaxLength"/> characters.</param>
    public void SetDetails(string fileName, string? sdiUuid, string? response, string? error)
    {
        FileName = fileName;
        SdiUuid = sdiUuid;
        Response = response;
        Error = error is { Length: > ErrorMaxLength } ? error[..ErrorMaxLength] : error;
    }
}
