// <copyright file="RequisitionOrderConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Creates the draft purchase order of a conversion (Laravel "Mod045Mod046ConversionAdapter::convertToPurchaseOrder") with the
/// purchase order writer of the procurement module: supplier eligibility, gapless numbering, pricing and the order journal
/// are those of a purchase order created by hand. A catalogue entry is kept on the line only when it belongs to the supplier;
/// the delivery date of a line is its requisition date, else the date of the order (default: 14 days from today); the cost
/// center and the project go on the header when every line agrees.
/// </summary>
/// <param name="writer">The purchase order writer.</param>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="catalogs">The supplier catalogue entries.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequisitionOrderConverter(
    PurchaseOrderWriter writer,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<Supplier> suppliers,
    IRepository<SupplierCatalog> catalogs,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const int DefaultDeliveryDays = 14;

    /// <summary>
    /// Creates the draft order.
    /// </summary>
    /// <param name="supplierId">The supplier of the order.</param>
    /// <param name="plan">The checked plan.</param>
    /// <param name="documentLines">The lines of the order (consolidated or not).</param>
    /// <param name="command">The conversion request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order created, saved, with its line identifiers.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The supplier is unknown or may not receive orders (422).</exception>
    public Task<ConvertedDocument> CreateAsync(Guid? supplierId, ConversionPlan plan, IReadOnlyList<PreparedConversionLine> documentLines, ConvertRequisitionsCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(documentLines);
        ArgumentNullException.ThrowIfNull(command);
        return CreateCoreAsync(supplierId, plan, documentLines, command, cancellationToken);
    }

    private static Guid? Uniform(IEnumerable<Guid?> values)
    {
        var distinct = values.Select(v => v?.ToString() ?? string.Empty).Distinct(StringComparer.Ordinal).ToList();
        return distinct.Count == 1 && distinct[0].Length > 0 ? Guid.Parse(distinct[0]) : null;
    }

    private async Task<ConvertedDocument> CreateCoreAsync(Guid? supplierId, ConversionPlan plan, IReadOnlyList<PreparedConversionLine> documentLines, ConvertRequisitionsCommand command, CancellationToken cancellationToken)
    {
        var supplier = (supplierId is { } id ? await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw ProcurementErrors.RuleViolation("supplier_id", "The selected supplier id is invalid.");

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var deliveryDate = command.ExpectedDeliveryDate;
        var lines = new List<PurchaseOrderLineInput>();
        foreach (var line in documentLines)
        {
            deliveryDate ??= line.RequestedDeliveryDate;
            lines.Add(new PurchaseOrderLineInput
            {
                Description = line.Description,
                QuantityOrdered = line.Quantity,
                UnitPrice = line.EstimatedUnitPrice,
                Uom = line.UnitOfMeasure,
                SupplierCatalogId = await CatalogOfAsync(line.SupplierCatalogId, supplier.Id, cancellationToken).ConfigureAwait(false),
                ExpectedDeliveryDate = line.RequestedDeliveryDate ?? deliveryDate,
                CostCenterId = line.CostCenterId,
                ProjectId = line.ProjectId,
            });
        }

        var singleRequisition = plan.Requisitions.Count == 1 ? plan.Requisitions[0].Id : (Guid?)null;
        var input = new PurchaseOrderInput
        {
            SupplierId = new Optional<Guid?>(supplier.Id),
            OrderDate = new Optional<DateOnly?>(today),
            ExpectedDeliveryDate = new Optional<DateOnly?>(deliveryDate ?? today.AddDays(DefaultDeliveryDays)),
            Currency = new Optional<string?>(plan.Currency),
            Notes = new Optional<string?>(command.Notes),
            CostCenterId = new Optional<Guid?>(Uniform(plan.Prepared.Select(p => p.CostCenterId))),
            ProjectId = new Optional<Guid?>(Uniform(plan.Prepared.Select(p => p.ProjectId))),
            DepartmentId = new Optional<Guid?>(plan.Requisitions[0].DepartmentId),
            PurchaseRequisitionId = new Optional<Guid?>(singleRequisition),
            Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines),
        };
        var order = await writer.CreateAsync(input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var created = await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        return new ConvertedDocument(order.Id, order.OrderNumber, [.. created.OrderBy(l => l.LineNumber).Select(l => l.Id)]);
    }

    private async Task<Guid?> CatalogOfAsync(Guid? catalogId, Guid supplierId, CancellationToken cancellationToken)
    {
        if (catalogId is not { } id)
        {
            return null;
        }

        var entry = await catalogs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return entry is not null && entry.SupplierId == supplierId ? id : null;
    }
}
