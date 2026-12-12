// <copyright file="RmaTraceabilityChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// Checks the lot and the serial number of a returned line against the stock records (Laravel "ReturnEligibilityService::lotOf" and
/// "serialOf"): the goods must be known to the stock when the policy requires a lot match, and a serial number must have been sold to the
/// customer and be in no other open return.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="rmas">The RMA authorisations.</param>
/// <param name="rmaLines">The lines of the RMA authorisations.</param>
public sealed class RmaTraceabilityChecker(
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<StockItem> stockItems,
    IRepository<RmaAuthorization> rmas,
    IRepository<RmaAuthorizationLine> rmaLines)
{
    /// <summary>
    /// Finds the stock lot of a returned product.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="lotNumber">The lot number, when given.</param>
    /// <param name="policy">The policy that applies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot; <see langword="null"/> without a lot number or when the lot is unknown and the policy does not require it.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The lot is unknown and the policy requires it.</exception>
    public Task<StockLot?> LotOfAsync(Guid productId, string? lotNumber, RmaPolicy policy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return string.IsNullOrEmpty(lotNumber) ? Task.FromResult<StockLot?>(null) : LotCoreAsync(productId, lotNumber, policy, cancellationToken);
    }

    /// <summary>
    /// Finds the serial number of a returned product and checks that it was sold to the customer.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="serialNumber">The serial number, when given.</param>
    /// <param name="source">The source document of the return.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="policy">The policy that applies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The serial record; <see langword="null"/> without a serial number or when it is unknown and the policy does not require it.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The serial number is unknown, or was sold to someone else.</exception>
    public Task<StockSerialNumber?> SerialOfAsync(Guid productId, string? serialNumber, RmaSource source, Guid customerId, RmaPolicy policy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(policy);
        return string.IsNullOrEmpty(serialNumber) ? Task.FromResult<StockSerialNumber?>(null) : SerialCoreAsync(productId, serialNumber, source, customerId, policy, cancellationToken);
    }

    /// <summary>
    /// Tells whether a serial number is already in a return that is not rejected or settled.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when an open return holds the serial number.</returns>
    public Task<bool> InOpenReturnAsync(string serialNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(serialNumber);
        return InOpenCoreAsync(serialNumber, cancellationToken);
    }

    private async Task<HashSet<Guid>> StockItemsOfAsync(Guid productId, CancellationToken cancellationToken) =>
        [.. (await stockItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false)).Select(i => i.Id)];

    private async Task<StockLot?> LotCoreAsync(Guid productId, string lotNumber, RmaPolicy policy, CancellationToken cancellationToken)
    {
        var items = await StockItemsOfAsync(productId, cancellationToken).ConfigureAwait(false);
        var found = (await lots.ListAsync(l => l.LotNumber == lotNumber, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(l => l.ProductId == productId || items.Contains(l.StockItemId));
        return found is null && policy.RequireLotMatch ? throw RmaEngineErrors.UnknownLot(lotNumber) : found;
    }

    private async Task<StockSerialNumber?> SerialCoreAsync(Guid productId, string serialNumber, RmaSource source, Guid customerId, RmaPolicy policy, CancellationToken cancellationToken)
    {
        var items = await StockItemsOfAsync(productId, cancellationToken).ConfigureAwait(false);
        var serial = (await serials.ListAsync(s => s.SerialNumber == serialNumber, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(s => items.Contains(s.StockItemId));
        if (serial is null)
        {
            return policy.RequireLotMatch ? throw RmaEngineErrors.UnknownSerial(serialNumber) : null;
        }

        var soldToOther = serial.ContactId is { } soldTo && soldTo != customerId;
        var soldOnOther = string.Equals(source.Type, RmaEngineSourceTypes.Invoice, StringComparison.Ordinal) && serial.InvoiceId is { } soldOn && soldOn != source.Id;
        return soldToOther || soldOnOther ? throw RmaEngineErrors.SerialSoldElsewhere(serialNumber) : serial;
    }

    private async Task<bool> InOpenCoreAsync(string serialNumber, CancellationToken cancellationToken)
    {
        var held = await rmaLines.ListAsync(l => l.SerialNumber == serialNumber, cancellationToken).ConfigureAwait(false);
        if (held.Count == 0)
        {
            return false;
        }

        var ids = held.Select(l => l.RmaId).Distinct().ToList();
        return await rmas.AnyAsync(r => ids.Contains(r.Id) && r.Status != RmaEngineStatuses.Rejected && r.Status != RmaEngineStatuses.Settled, cancellationToken).ConfigureAwait(false);
    }
}
