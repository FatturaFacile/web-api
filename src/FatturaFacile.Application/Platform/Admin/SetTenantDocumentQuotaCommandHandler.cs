// <copyright file="SetTenantDocumentQuotaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="SetTenantDocumentQuotaCommand"/> and answers with the usage of that company.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant context, switched to the company to count its documents.</param>
/// <param name="counter">The document counter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetTenantDocumentQuotaCommandHandler(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDocumentUsageCounter counter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SetTenantDocumentQuotaCommand, DocumentQuotaDto>
{
    /// <inheritdoc/>
    public Task<DocumentQuotaDto> Handle(SetTenantDocumentQuotaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentQuotaDto> HandleCoreAsync(SetTenantDocumentQuotaCommand command, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(command.TenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.TenantNotFound, "The company does not exist.", parameters: null);
        tenant.ChangeDocumentQuotaPoints(command.Points.Value);
        tenants.Update(tenant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var previous = tenantProvider.TenantId;
        tenantProvider.SetTenant(tenant.Id);
        try
        {
            var year = clock.UtcNow.Year;
            var invoices = await counter.CountInvoicesAsync(year, cancellationToken).ConfigureAwait(false);
            var commercial = await counter.CountCommercialDocumentsAsync(year, cancellationToken).ConfigureAwait(false);
            return DocumentQuotaUsage.Describe(tenant.DocumentQuotaPoints, invoices, commercial, year);
        }
        finally
        {
            tenantProvider.SetTenant(previous);
        }
    }
}
