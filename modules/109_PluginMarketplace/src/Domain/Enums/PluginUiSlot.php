<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

/**
 * Places of the web client where an installed plugin can render a declarative widget (see PluginSlotOutletComponent).
 */
enum PluginUiSlot: string
{
    case DashboardWidgets = 'dashboard.widgets';
    case InvoiceDetailSidebar = 'invoice.detail.sidebar';
    case SettingsIntegrations = 'settings.integrations';
    case PayrollToolbar = 'payroll.toolbar';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
