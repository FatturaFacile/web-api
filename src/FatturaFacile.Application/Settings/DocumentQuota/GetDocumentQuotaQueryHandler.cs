// <copyright file="GetDocumentQuotaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.DocumentQuota;

/// <summary>
/// Handles <see cref="GetDocumentQuotaQuery"/>: an invoice costs one point, a commercial document a tenth.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="counter">The document counter.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDocumentQuotaQueryHandler(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDocumentUsageCounter counter,
    IDateTimeProvider clock) : IRequestHandler<GetDocumentQuotaQuery, DocumentQuotaDto>
{
    /// <summary>
    /// The points an invoice costs.
    /// </summary>
    public const decimal InvoicePoints = DocumentQuotaUsage.InvoicePoints;

    /// <summary>
    /// The points a commercial document costs.
    /// </summary>
    public const decimal CommercialDocumentPoints = DocumentQuotaUsage.CommercialDocumentPoints;

    /// <inheritdoc/>
    public Task<DocumentQuotaDto> Handle(GetDocumentQuotaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DocumentQuotaDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        var year = clock.UtcNow.Year;
        var invoices = await counter.CountInvoicesAsync(year, cancellationToken).ConfigureAwait(false);
        var commercial = await counter.CountCommercialDocumentsAsync(year, cancellationToken).ConfigureAwait(false);
        return DocumentQuotaUsage.Describe(tenant.DocumentQuotaPoints, invoices, commercial, year);
    }
}
