// <copyright file="SetTenantDocumentQuotaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Settings.DocumentQuota;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Sets or removes the yearly document quota of a company ("PUT /api/v1/admin/tenants/{id}/document-quota").
/// </summary>
/// <param name="TenantId">The company.</param>
public sealed record SetTenantDocumentQuotaCommand(Guid TenantId) : ICommand<DocumentQuotaDto>, ITransactionalRequest
{
    /// <summary>Gets the limit in points; a value of <see langword="null"/> removes it. The field must be sent.</summary>
    public Optional<decimal?> Points { get; init; }
}
