<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

/**
 * Event hooks a plugin can subscribe to, each with the scope the plugin must have been granted to receive the payload.
 */
enum PluginHook: string
{
    case InvoiceIssued = 'invoice.issued';
    case InvoicePaid = 'invoice.paid';
    case LedgerEntryPosted = 'ledger.entry.posted';
    case PayrollRunClosed = 'payroll.run.closed';
    case BankStatementImported = 'bank.statement.imported';
    case ShipmentCreated = 'shipment.created';
    case PosSaleCompleted = 'pos.sale.completed';
    case StockMoved = 'inventory.stock.moved';

    public function requiredPermission(): PluginPermission
    {
        return match ($this) {
            self::InvoiceIssued, self::InvoicePaid => PluginPermission::ReadInvoices,
            self::LedgerEntryPosted => PluginPermission::ReadGlEntries,
            self::PayrollRunClosed => PluginPermission::ReadPayroll,
            self::BankStatementImported => PluginPermission::ReadBankTransactions,
            self::ShipmentCreated => PluginPermission::ReadShipments,
            self::PosSaleCompleted => PluginPermission::ReadSales,
            self::StockMoved => PluginPermission::ReadInventory,
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
