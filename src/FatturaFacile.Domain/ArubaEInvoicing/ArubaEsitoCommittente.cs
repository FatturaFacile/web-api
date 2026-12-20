// <copyright file="ArubaEsitoCommittente.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The answer of the buyer (accepts or refuses) to a received invoice.</summary>
public sealed class ArubaEsitoCommittente : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the transmission the answer is about.</summary>
    public Guid? ArubaTransmissionId { get; set; }

    /// <summary>Gets or sets the name of the invoice file.</summary>
    public string Filename { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the invoice at the SDI.</summary>
    public string SdiId { get; set; } = string.Empty;

    /// <summary>Gets or sets the answer, see <see cref="ArubaEsitoCodes"/>.</summary>
    public string Esito { get; set; } = ArubaEsitoCodes.Accepted;

    /// <summary>Gets or sets the number of the invoice.</summary>
    public string? Numero { get; set; }

    /// <summary>Gets or sets the year of the invoice.</summary>
    public int? Anno { get; set; }

    /// <summary>Gets or sets the position of the invoice in the file.</summary>
    public int? Posizione { get; set; }

    /// <summary>Gets or sets the reason of a refusal.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the identifier of the message at Aruba.</summary>
    public string? MessageId { get; set; }

    /// <summary>Gets or sets the name of the file of the answer.</summary>
    public string? EsitoFilename { get; set; }

    /// <summary>Gets or sets the state, see <see cref="ArubaEsitoStatuses"/>.</summary>
    public string Status { get; set; } = ArubaEsitoStatuses.Submitted;

    /// <summary>Gets or sets the code of the error.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the description of the error.</summary>
    public string? ErrorDescription { get; set; }

    /// <summary>Gets or sets when the answer was sent.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets when the state was last read from Aruba.</summary>
    public DateTime? LastCheckedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
