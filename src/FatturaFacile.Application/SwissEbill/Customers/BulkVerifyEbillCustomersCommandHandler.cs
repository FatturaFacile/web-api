// <copyright file="BulkVerifyEbillCustomersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Handles <see cref="BulkVerifyEbillCustomersCommand"/> within the request (there is no job queue). A customer whose
/// lookup fails keeps its previous state.
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="customers">The customer directory.</param>
public sealed class BulkVerifyEbillCustomersCommandHandler(
    EbillSettingStore settings,
    IRepository<Contact> contacts,
    EbillCustomerDirectory customers)
    : IRequestHandler<BulkVerifyEbillCustomersCommand, EbillBulkVerifyDto>
{
    /// <inheritdoc />
    public Task<EbillBulkVerifyDto> Handle(BulkVerifyEbillCustomersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureKnown(List<Guid> ids, IReadOnlyList<Contact> found)
    {
        var known = found.Where(c => !c.IsDeleted).Select(c => c.Id).ToHashSet();
        var errors = ids
            .Select((id, index) => (Id: id, Field: string.Create(CultureInfo.InvariantCulture, $"customer_ids.{index}")))
            .Where(entry => !known.Contains(entry.Id))
            .ToDictionary(entry => entry.Field, _ => (IReadOnlyList<string>)["The selected customer is invalid."], StringComparer.Ordinal);
        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private async Task<EbillBulkVerifyDto> HandleCoreAsync(BulkVerifyEbillCustomersCommand request, CancellationToken cancellationToken)
    {
        var ids = request.CustomerIds.ToList();
        var all = ids.Count == 0;
        var found = await contacts.ListAsync(c => all || ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        if (!all)
        {
            EnsureKnown(ids, found);
        }

        var setting = await settings.FindDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (setting is not { EbillEnabled: true })
        {
            throw new BusinessRuleViolationException(EbillErrors.EbillDisabled, "Swiss eBill is not enabled for this company.");
        }

        foreach (var id in found.Where(c => !string.Equals(c.Type, ContactTypes.Supplier, StringComparison.Ordinal)).Select(c => c.Id).Order())
        {
            var contact = await customers.RequireAsync(id, cancellationToken).ConfigureAwait(false);
            try
            {
                _ = await customers.SyncAsync(contact, request.ForceRefresh, cancellationToken).ConfigureAwait(false);
            }
            catch (EbillGatewayException)
            {
                // The customer keeps its previous state; the next run tries again.
            }
        }

        return new EbillBulkVerifyDto(ids.Count, all);
    }
}
