// <copyright file="GoodsReceivingWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The records the goods receiving tests work with.
/// </summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="Foreign">Another tenant.</param>
/// <param name="OwnerEmail">An owner (a buyer) with procurement access.</param>
/// <param name="AccountantEmail">An accountant (not a buyer) that may write procurement.</param>
/// <param name="ReaderEmail">A read-only member.</param>
/// <param name="DeniedEmail">A member whose procurement access is denied.</param>
/// <param name="Supplier">The supplier of the orders.</param>
/// <param name="Warehouse">The receiving warehouse.</param>
/// <param name="Bin">A storage bin of the warehouse.</param>
/// <param name="QuarantineBin">A bin of the quarantine zone of the warehouse.</param>
/// <param name="OtherWarehouse">Another warehouse.</param>
/// <param name="OtherBin">A bin of the other warehouse.</param>
/// <param name="Category">The category of the items.</param>
/// <param name="PlainItem">An item without tracking.</param>
/// <param name="LotItem">A lot-tracked item.</param>
/// <param name="SerialItem">A serial-tracked item.</param>
/// <param name="ExpiryItem">An item with a shelf life.</param>
/// <param name="PlainCatalog">The catalogue entry of the plain item.</param>
/// <param name="LotCatalog">The catalogue entry of the lot item.</param>
/// <param name="SerialCatalog">The catalogue entry of the serial item.</param>
/// <param name="ExpiryCatalog">The catalogue entry of the expiry item.</param>
public sealed record GoodsReceivingWorld(
    Guid Tenant,
    Guid Foreign,
    string OwnerEmail,
    string AccountantEmail,
    string ReaderEmail,
    string DeniedEmail,
    Guid Supplier,
    Guid Warehouse,
    Guid Bin,
    Guid QuarantineBin,
    Guid OtherWarehouse,
    Guid OtherBin,
    Guid Category,
    Guid PlainItem,
    Guid LotItem,
    Guid SerialItem,
    Guid ExpiryItem,
    Guid PlainCatalog,
    Guid LotCatalog,
    Guid SerialCatalog,
    Guid ExpiryCatalog);
