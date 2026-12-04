<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

use Modules\PluginMarketplace\Domain\Contracts\IBankConnectorPlugin;
use Modules\PluginMarketplace\Domain\Contracts\ICarrierAdapterPlugin;
use Modules\PluginMarketplace\Domain\Contracts\IDashboardWidgetPlugin;
use Modules\PluginMarketplace\Domain\Contracts\IFiscalRegimePlugin;
use Modules\PluginMarketplace\Domain\Contracts\IPayrollExportPlugin;
use Modules\PluginMarketplace\Domain\Contracts\IPosHardwareDriverPlugin;

/**
 * Typed extension points: each one is bound to the PHP contract the plugin handler must implement.
 */
enum PluginExtensionPoint: string
{
    case FiscalRegime = 'fiscal_regime';
    case BankConnector = 'bank_connector';
    case CarrierAdapter = 'carrier_adapter';
    case PayrollExport = 'payroll_export';
    case PosHardwareDriver = 'pos_hardware_driver';
    case DashboardWidget = 'dashboard_widget';

    /**
     * @return class-string
     */
    public function contract(): string
    {
        return match ($this) {
            self::FiscalRegime => IFiscalRegimePlugin::class,
            self::BankConnector => IBankConnectorPlugin::class,
            self::CarrierAdapter => ICarrierAdapterPlugin::class,
            self::PayrollExport => IPayrollExportPlugin::class,
            self::PosHardwareDriver => IPosHardwareDriverPlugin::class,
            self::DashboardWidget => IDashboardWidgetPlugin::class,
        };
    }

    public function requiredPermission(): ?PluginPermission
    {
        return match ($this) {
            self::DashboardWidget => PluginPermission::RenderDashboardWidgets,
            self::BankConnector => PluginPermission::ReadBankTransactions,
            self::CarrierAdapter => PluginPermission::ReadShipments,
            self::PayrollExport => PluginPermission::ReadPayroll,
            self::PosHardwareDriver => PluginPermission::ReadSales,
            self::FiscalRegime => null,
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
