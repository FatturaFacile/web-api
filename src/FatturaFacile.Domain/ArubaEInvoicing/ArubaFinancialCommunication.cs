// <copyright file="ArubaFinancialCommunication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>A financial communication sent to the Tax Agency through Aruba.</summary>
public sealed class ArubaFinancialCommunication : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the type, see <see cref="ArubaFinancialCommunicationTypes"/>; the spelling follows the Aruba contract.</summary>
    public string ComunicationType { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the request at Aruba.</summary>
    public string? RequestId { get; set; }

    /// <summary>Gets or sets the name of the file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the identifier of the file at Aruba.</summary>
    public string? FileId { get; set; }

    /// <summary>Gets or sets the state, see <see cref="ArubaFinancialCommunicationStatuses"/>.</summary>
    public string Status { get; set; } = ArubaFinancialCommunicationStatuses.Pending;

    /// <summary>Gets or sets the result of the processing.</summary>
    public string? Result { get; set; }

    /// <summary>Gets or sets the result of the notification.</summary>
    public string? NotifyResult { get; set; }

    /// <summary>Gets or sets the result of the elaboration at the Tax Agency.</summary>
    public string? ElaboratedResult { get; set; }

    /// <summary>Gets or sets when the Tax Agency issued the receipt.</summary>
    public DateTime? ReceiptAt { get; set; }

    /// <summary>Gets or sets a value indicating whether Aruba keeps the proof of preservation.</summary>
    public bool PddAvailable { get; set; }

    /// <summary>Gets or sets the stored path of the proof of preservation.</summary>
    public string? PddPath { get; set; }

    /// <summary>Gets or sets the error.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the stored path of the file that was sent.</summary>
    public string? SourcePath { get; set; }

    /// <summary>Gets or sets when the file was sent.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets when the state was last read from Aruba.</summary>
    public DateTime? LastCheckedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
