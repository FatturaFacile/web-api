<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

/**
 * RBAC scopes a plugin can request. The administrator consents to the exact set before the installation (and again on every upgrade); a hook, a UI slot or
 * an extension point can only be declared when its scope is requested, and the sandbox refuses outbound HTTP without OutboundHttpDomains.
 */
enum PluginPermission: string
{
    case ReadInvoices = 'ReadInvoices';
    case WriteInvoices = 'WriteInvoices';
    case ReadContacts = 'ReadContacts';
    case ReadInventory = 'ReadInventory';
    case WriteInventory = 'WriteInventory';
    case ReadGlEntries = 'ReadGlEntries';
    case WriteGlEntries = 'WriteGlEntries';
    case ReadPayroll = 'ReadPayroll';
    case WritePayroll = 'WritePayroll';
    case ReadBankTransactions = 'ReadBankTransactions';
    case WriteBankTransactions = 'WriteBankTransactions';
    case ReadShipments = 'ReadShipments';
    case WriteShipments = 'WriteShipments';
    case ReadSales = 'ReadSales';
    case RenderDashboardWidgets = 'RenderDashboardWidgets';
    case OutboundHttpDomains = 'OutboundHttpDomains';

    public function risk(): PluginRisk
    {
        return match ($this) {
            self::ReadInvoices, self::ReadContacts, self::ReadInventory, self::ReadShipments, self::ReadSales, self::RenderDashboardWidgets => PluginRisk::Low,
            self::WriteInventory, self::WriteShipments, self::ReadGlEntries, self::ReadBankTransactions, self::OutboundHttpDomains => PluginRisk::Medium,
            self::WriteInvoices, self::WriteGlEntries, self::ReadPayroll, self::WritePayroll, self::WriteBankTransactions => PluginRisk::High,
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
