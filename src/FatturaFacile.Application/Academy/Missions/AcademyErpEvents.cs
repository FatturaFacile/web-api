// <copyright file="AcademyErpEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// The names of the ERP events the Academy missions wait for (the "target_event" of the seeded missions).
/// </summary>
public static class AcademyErpEvents
{
    /// <summary>A payroll run was finalized.</summary>
    public const string PayrollRunFinalized = "accounting.payroll.run_finalized";

    /// <summary>A journal was posted.</summary>
    public const string JournalPosted = "general_ledger.journal.posted";

    /// <summary>A fiscal period was closed.</summary>
    public const string PeriodClosed = "general_ledger.period.closed";

    /// <summary>An employee was hired.</summary>
    public const string EmployeeHired = "hr.employee.hired";

    /// <summary>A leave request was approved (no leave module is ported yet).</summary>
    public const string LeaveApproved = "hr.leave.approved";

    /// <summary>A stock movement was created (no stock ledger is ported yet).</summary>
    public const string InventoryMovementCreated = "inventory.movement_created";

    /// <summary>An invoice was drafted.</summary>
    public const string InvoiceDrafted = "invoicing.invoice.drafted";

    /// <summary>An invoice was posted (issued).</summary>
    public const string InvoicePosted = "invoicing.invoice.posted";

    /// <summary>An MRP run completed (MRP is not ported yet).</summary>
    public const string MrpCompleted = "mfg.mrp.completed";

    /// <summary>Goods were received.</summary>
    public const string GoodsReceived = "procurement.goods_received";

    /// <summary>A purchase order was approved.</summary>
    public const string PurchaseOrderApproved = "procurement.purchase_order.approved";

    /// <summary>A sales order was approved.</summary>
    public const string SalesOrderApproved = "sales.order.approved";

    /// <summary>A sales order was created.</summary>
    public const string SalesOrderCreated = "sales.order.created";

    /// <summary>A bank reconciliation completed.</summary>
    public const string BankReconciliationCompleted = "treasury.bank_reconciliation.completed";
}
