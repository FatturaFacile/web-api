// <copyright file="InvoiceMatchReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Reads matching runs and turns them into resources with the invoice, the supplier and the order they refer to.
/// </summary>
/// <param name="runs">The matching runs.</param>
/// <param name="matchLines">The lines of the runs.</param>
/// <param name="resolutions">The resolutions of the runs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="contacts">The supplier contacts.</param>
/// <param name="users">The users.</param>
public sealed class InvoiceMatchReader(
    IRepository<InvoiceMatchingRun> runs,
    IRepository<InvoiceMatchLine> matchLines,
    IRepository<InvoiceMatchResolution> resolutions,
    IRepository<PassiveInvoice> invoices,
    IRepository<PurchaseOrder> orders,
    IRepository<Contact> contacts,
    IUserDirectory users)
{
    /// <summary>
    /// Finds a run of the tenant.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The run does not exist or belongs to another tenant.</exception>
    public Task<InvoiceMatchingRun> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Presents runs without their lines and resolutions (a list).
    /// </summary>
    /// <param name="rows">The runs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources, in the order of the runs.</returns>
    public Task<IReadOnlyList<InvoiceMatchRunDto>> PresentAsync(IReadOnlyList<InvoiceMatchingRun> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, withDetail: false, cancellationToken);
    }

    /// <summary>
    /// Presents one run with its lines and its resolutions.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<InvoiceMatchRunDto> PresentDetailAsync(InvoiceMatchingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PresentDetailCoreAsync(run, cancellationToken);
    }

    private async Task<InvoiceMatchRunDto> PresentDetailCoreAsync(InvoiceMatchingRun run, CancellationToken cancellationToken) =>
        (await PresentCoreAsync([run], withDetail: true, cancellationToken).ConfigureAwait(false))[0];

    private async Task<InvoiceMatchingRun> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
        ?? throw FatturaFacile.Domain.Exceptions.EntityNotFoundException.For(nameof(InvoiceMatchingRun), id);

    private async Task<IReadOnlyList<InvoiceMatchRunDto>> PresentCoreAsync(IReadOnlyList<InvoiceMatchingRun> rows, bool withDetail, CancellationToken cancellationToken)
    {
        var invoiceIds = rows.Select(r => r.PassiveInvoiceId).Distinct().ToList();
        var invoiceRows = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var supplierIds = invoiceRows.Values.Select(i => i.SupplierId).Distinct().ToList();
        var supplierNames = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var orderIds = rows.Select(r => r.PurchaseOrderId).OfType<Guid>().Distinct().ToList();
        var numbers = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.PoNumber);
        var runIds = rows.Select(r => r.Id).ToList();
        var lineRows = withDetail ? (await matchLines.ListAsync(l => runIds.Contains(l.RunId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.RunId) : null;
        var resolutionRows = withDetail ? (await resolutions.ListAsync(r => runIds.Contains(r.RunId), cancellationToken).ConfigureAwait(false)).ToLookup(r => r.RunId) : null;
        var actors = await ActorNamesAsync(withDetail ? resolutionRows!.SelectMany(g => g) : [], cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows.Select(run =>
            {
                var invoice = invoiceRows.GetValueOrDefault(run.PassiveInvoiceId);
                var supplier = invoice is null ? null : supplierNames.GetValueOrDefault(invoice.SupplierId);
                var number = run.PurchaseOrderId is { } orderId ? numbers.GetValueOrDefault(orderId) : null;
                (IReadOnlyList<InvoiceMatchLineDto>, IReadOnlyList<InvoiceMatchResolutionDto>)? detail = withDetail
                    ? (
                        [.. lineRows![run.Id].OrderBy(l => l.LineNumber).Select(InvoiceMatchPresenter.MapLine)],
                        [.. resolutionRows![run.Id].OrderBy(r => r.ResolvedAt).ThenBy(r => r.Id).Select(r => InvoiceMatchPresenter.MapResolution(r, r.ActorId is { } actor ? actors.GetValueOrDefault(actor) : null))])
                    : null;
                return InvoiceMatchPresenter.MapRun(run, invoice, (string.IsNullOrWhiteSpace(supplier) ? null : supplier, number), detail);
            }),
        ];
    }

    private async Task<Dictionary<Guid, string>> ActorNamesAsync(IEnumerable<InvoiceMatchResolution> rows, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var id in rows.Select(r => r.ActorId).OfType<Guid>().Distinct())
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } user)
            {
                names[id] = user.Name;
            }
        }

        return names;
    }
}
