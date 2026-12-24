// <copyright file="CustomsDeclarationInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A sales invoice cleared by a declaration ("customs_declaration_invoices").</summary>
public sealed class CustomsDeclarationInvoice : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration.</summary>
    public Guid DeclarationId { get; set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid InvoiceId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
