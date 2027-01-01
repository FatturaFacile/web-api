// <copyright file="ConsignmentRegisterWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Writes the register of Art. 50 co. 5-bis DL 331/1993 with progressive numbers.
/// </summary>
/// <param name="entries">The register.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="executor">The query executor.</param>
public sealed class ConsignmentRegisterWriter(
    IRepository<ConsignmentRegisterEntry> entries,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IQueryExecutor executor)
{
    private int? _last;

    /// <summary>Appends an entry.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="movement">The movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(ConsignmentAgreement agreement, ConsignmentMovement movement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(movement);
        return RecordCoreAsync(agreement, movement, cancellationToken);
    }

    private async Task RecordCoreAsync(ConsignmentAgreement agreement, ConsignmentMovement movement, CancellationToken cancellationToken)
    {
        var partner = await contacts.GetByIdAsync(agreement.PartnerId, cancellationToken).ConfigureAwait(false);
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var entry = new ConsignmentRegisterEntry
        {
            EntryNumber = await NextNumberAsync(cancellationToken).ConfigureAwait(false),
            AgreementId = agreement.Id,
            LotPositionId = movement.LotPositionId,
            EntryDate = movement.EntryDate,
            MovementType = movement.MovementType,
            Direction = agreement.Direction,
            PartnerId = agreement.PartnerId,
            PartnerVatNumber = partner?.VatNumber,
            PartnerCountry = partner?.Country,
            DdtNumber = movement.DdtNumber,
            DdtDate = movement.DdtDate,
            ProductId = movement.ProductId,
            BatchOrSerialNumber = movement.BatchOrSerialNumber,
            QuantityLoaded = movement.Loaded,
            QuantityUnloaded = movement.Unloaded,
            QuantityReturned = movement.Returned,
            InvoiceId = movement.InvoiceId,
            InvoiceReference = movement.InvoiceReference,
            IntrastatSection = ConsignmentRules.IntrastatSection(agreement.FiscalJurisdiction, agreement.Direction, tenant?.Country, partner?.Country),
            FiscalNote = ConsignmentRules.RegisterNoteKey(agreement.FiscalJurisdiction, agreement.Direction, movement.MovementType),
        };
        entry.AssignTenant(tenantProvider.TenantId);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<int> NextNumberAsync(CancellationToken cancellationToken)
    {
        if (_last is null)
        {
            var newest = await executor.ToListAsync(
                entries.Query().OrderByDescending(e => e.EntryNumber).Select(e => e.EntryNumber).Take(1),
                cancellationToken).ConfigureAwait(false);
            _last = newest.Count == 0 ? 0 : newest[0];
        }

        _last++;
        return _last.Value;
    }
}
