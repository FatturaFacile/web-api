<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Support\Collection;
use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\ToleranceScope;
use Modules\GoodsReceiving\Models\ToleranceSetting;
use Modules\Procurement\Services\ProcurementSettingsService;
use Modules\Procurement\Support\Decimal;

/**
 * The delivery tolerance of an order line: the most specific setting wins — purchase order line, item, supplier, tenant default. Without a tenant default
 * row the receipt tolerances of the procurement settings apply, in `warn` mode. One instance reads the settings of the tenant once.
 */
final class ToleranceResolver
{
    /** @var Collection<int, ToleranceSetting>|null */
    private ?Collection $settings = null;

    public function __construct(private readonly ProcurementSettingsService $procurementSettings) {}

    /**
     * @return array{over: string, under: string, mode: EnforcementMode, source: string}
     */
    public function resolve(string $tenantId, ?string $purchaseOrderLineId, ?string $itemId, ?string $supplierId): array
    {
        $settings = $this->settings();

        $candidates = [
            [ToleranceScope::PurchaseOrderLine, $purchaseOrderLineId],
            [ToleranceScope::Item, $itemId],
            [ToleranceScope::Supplier, $supplierId],
        ];

        foreach ($candidates as [$scope, $scopeId]) {
            if ($scopeId === null) {
                continue;
            }

            $found = $settings->first(static fn (ToleranceSetting $setting): bool => $setting->scope_type === $scope && (string) $setting->scope_id === $scopeId);

            if ($found !== null) {
                return $this->from($found);
            }
        }

        $tenant = $settings->first(static fn (ToleranceSetting $setting): bool => $setting->scope_type === ToleranceScope::Tenant);

        return $tenant !== null ? $this->from($tenant) : $this->defaultFor($tenantId);
    }

    /**
     * The tenant default as it applies when nothing more specific is set.
     *
     * @return array{over: string, under: string, mode: EnforcementMode, source: string}
     */
    public function defaultFor(string $tenantId): array
    {
        $tenant = $this->settings()->first(static fn (ToleranceSetting $setting): bool => $setting->scope_type === ToleranceScope::Tenant);

        if ($tenant !== null) {
            return $this->from($tenant);
        }

        $procurement = $this->procurementSettings->forTenant($tenantId);

        return [
            'over' => Decimal::of($procurement->over_receipt_tolerance_percent, 2),
            'under' => Decimal::of($procurement->under_receipt_tolerance_percent, 2),
            'mode' => EnforcementMode::Warn,
            'source' => 'procurement_settings',
        ];
    }

    /**
     * @return Collection<int, ToleranceSetting>
     */
    private function settings(): Collection
    {
        return $this->settings ??= ToleranceSetting::query()->get();
    }

    /**
     * @return array{over: string, under: string, mode: EnforcementMode, source: string}
     */
    private function from(ToleranceSetting $setting): array
    {
        return [
            'over' => Decimal::of($setting->over_delivery_tolerance_pct, 2),
            'under' => Decimal::of($setting->under_delivery_tolerance_pct, 2),
            'mode' => $setting->enforcement_mode,
            'source' => $setting->scope_type->value,
        ];
    }
}
