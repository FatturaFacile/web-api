<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\QcScope;
use Modules\GoodsReceiving\Enums\ToleranceScope;
use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\GoodsReceiving\Models\QcRule;
use Modules\GoodsReceiving\Models\ToleranceSetting;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockItemCategory;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;

/**
 * Delivery tolerance settings (tenant default, supplier, item, order line) and incoming quality-control protocols (item, item category, supplier).
 */
final readonly class GoodsReceivingSettingsService
{
    public function __construct(private ToleranceResolver $tolerances, private TenantContext $tenant) {}

    /**
     * @return array{items: list<array<string, mixed>>, effective_tenant_default: array{over_delivery_tolerance_pct: string, under_delivery_tolerance_pct: string, enforcement_mode: string, source: string}}
     */
    public function tolerances(): array
    {
        $rows = ToleranceSetting::query()->orderBy('scope_type')->orderBy('created_at')->get();
        $labels = $this->labels($rows->map(static fn (ToleranceSetting $row): array => [$row->scope_type->value, $row->scope_id])->all());
        $default = $this->tolerances->defaultFor((string) $this->tenant->getTenantId());

        return [
            'items' => $rows->map(static fn (ToleranceSetting $row): array => [
                'id' => (string) $row->id,
                'scope_type' => $row->scope_type->value,
                'scope_id' => $row->scope_id !== null ? (string) $row->scope_id : null,
                'scope_label' => $row->scope_id !== null ? ($labels[$row->scope_type->value.':'.$row->scope_id] ?? null) : null,
                'over_delivery_tolerance_pct' => (string) $row->over_delivery_tolerance_pct,
                'under_delivery_tolerance_pct' => (string) $row->under_delivery_tolerance_pct,
                'enforcement_mode' => $row->enforcement_mode->value,
            ])->values()->all(),
            'effective_tenant_default' => [
                'over_delivery_tolerance_pct' => $default['over'],
                'under_delivery_tolerance_pct' => $default['under'],
                'enforcement_mode' => $default['mode']->value,
                'source' => $default['source'],
            ],
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws GoodsReceivingException when the scope names no record of the company
     */
    public function saveTolerance(array $data): ToleranceSetting
    {
        $scope = ToleranceScope::from((string) $data['scope_type']);
        $scopeId = $scope === ToleranceScope::Tenant ? null : (string) ($data['scope_id'] ?? '');

        if ($scope !== ToleranceScope::Tenant && ! $this->scopeExists($scope->value, $scopeId)) {
            throw GoodsReceivingException::because('scope_invalid', ['scope' => $scope->value]);
        }

        $setting = ToleranceSetting::query()->where('scope_type', $scope->value)->when($scopeId === null, static fn ($query) => $query->whereNull('scope_id'), static fn ($query) => $query->where('scope_id', $scopeId))->first()
            ?? new ToleranceSetting(['tenant_id' => (string) $this->tenant->getTenantId(), 'scope_type' => $scope, 'scope_id' => $scopeId]);

        $setting->forceFill([
            'over_delivery_tolerance_pct' => $data['over_delivery_tolerance_pct'],
            'under_delivery_tolerance_pct' => $data['under_delivery_tolerance_pct'],
            'enforcement_mode' => EnforcementMode::from((string) $data['enforcement_mode']),
        ])->save();

        return $setting;
    }

    /**
     * @throws GoodsReceivingException when the setting is the tenant default
     */
    public function deleteTolerance(string $id): void
    {
        $setting = ToleranceSetting::query()->whereKey($id)->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

        if ($setting->scope_type === ToleranceScope::Tenant) {
            throw GoodsReceivingException::because('tenant_default_not_removable');
        }

        $setting->forceDelete();
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function qcRules(): array
    {
        $rows = QcRule::query()->orderBy('scope_type')->orderBy('created_at')->get();
        $labels = $this->labels($rows->map(static fn (QcRule $row): array => [$row->scope_type->value, (string) $row->scope_id])->all());

        return $rows->map(static fn (QcRule $row): array => [
            'id' => (string) $row->id,
            'scope_type' => $row->scope_type->value,
            'scope_id' => (string) $row->scope_id,
            'scope_label' => $labels[$row->scope_type->value.':'.$row->scope_id] ?? null,
            'is_required' => $row->is_required,
            'notes' => $row->notes,
        ])->values()->all();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws GoodsReceivingException when the scope names no record of the company
     */
    public function saveQcRule(array $data): QcRule
    {
        $scope = QcScope::from((string) $data['scope_type']);
        $scopeId = (string) $data['scope_id'];

        if (! $this->scopeExists($scope->value, $scopeId)) {
            throw GoodsReceivingException::because('scope_invalid', ['scope' => $scope->value]);
        }

        $rule = QcRule::query()->where('scope_type', $scope->value)->where('scope_id', $scopeId)->first()
            ?? new QcRule(['tenant_id' => (string) $this->tenant->getTenantId(), 'scope_type' => $scope, 'scope_id' => $scopeId]);

        $rule->forceFill(['is_required' => (bool) $data['is_required'], 'notes' => $data['notes'] ?? null])->save();

        return $rule;
    }

    public function deleteQcRule(string $id): void
    {
        $rule = QcRule::query()->whereKey($id)->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);
        $rule->forceDelete();
    }

    private function scopeExists(string $scope, ?string $id): bool
    {
        if ($id === null || $id === '') {
            return false;
        }

        return match ($scope) {
            'supplier' => Supplier::query()->whereKey($id)->exists(),
            'item' => StockItem::query()->whereKey($id)->exists(),
            'item_category' => StockItemCategory::query()->whereKey($id)->exists(),
            'purchase_order_line' => PurchaseOrderLine::query()->whereKey($id)->exists(),
            default => false,
        };
    }

    /**
     * Display labels of the scoped records, one query per scope type.
     *
     * @param  list<array{0: string, 1: string|null}>  $scopes
     * @return array<string, string>
     */
    private function labels(array $scopes): array
    {
        $byType = [];

        foreach ($scopes as [$type, $id]) {
            if ($id !== null) {
                $byType[$type][] = (string) $id;
            }
        }

        $labels = [];

        foreach (Supplier::query()->whereIn('id', $byType['supplier'] ?? [])->get(['id', 'company_name', 'supplier_code']) as $supplier) {
            $labels['supplier:'.$supplier->id] = trim($supplier->supplier_code.' '.$supplier->company_name);
        }

        foreach (StockItem::query()->whereIn('id', $byType['item'] ?? [])->get(['id', 'sku', 'name']) as $item) {
            $labels['item:'.$item->id] = trim($item->sku.' '.$item->name);
        }

        foreach (StockItemCategory::query()->whereIn('id', $byType['item_category'] ?? [])->get() as $category) {
            $labels['item_category:'.$category->id] = trim($category->code.' '.$category->name);
        }

        if (($byType['purchase_order_line'] ?? []) !== []) {
            $rows = DB::table('purchase_order_lines as l')->join('purchase_orders as o', 'o.id', '=', 'l.purchase_order_id')
                ->whereIn('l.id', $byType['purchase_order_line'])->get(['l.id', 'l.line_number', 'o.po_number', 'o.order_number']);

            foreach ($rows as $row) {
                $labels['purchase_order_line:'.$row->id] = ($row->po_number ?? $row->order_number).' #'.$row->line_number;
            }
        }

        return array_filter($labels, static fn (string $label): bool => $label !== '');
    }
}
