// <copyright file="GetDocumentQuotaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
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
    public const decimal InvoicePoints = 1.0m;

    /// <summary>
    /// The points a commercial document costs.
    /// </summary>
    public const decimal CommercialDocumentPoints = 0.1m;

    /// <inheritdoc/>
    public Task<DocumentQuotaDto> Handle(GetDocumentQuotaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static string Format(decimal points) => points.ToString("0.0", CultureInfo.InvariantCulture);

    private async Task<DocumentQuotaDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        var year = clock.UtcNow.Year;
        var invoices = await counter.CountInvoicesAsync(year, cancellationToken).ConfigureAwait(false);
        var commercial = await counter.CountCommercialDocumentsAsync(year, cancellationToken).ConfigureAwait(false);
        var used = (invoices * InvoicePoints) + (commercial * CommercialDocumentPoints);
        var limit = tenant.DocumentQuotaPoints;

        return new DocumentQuotaDto(
            Enabled: limit is not null,
            Limit: limit is null ? null : Format(limit.Value),
            Used: Format(used),
            Remaining: limit is null ? null : Format(limit.Value - used),
            Year: year);
    }
}
