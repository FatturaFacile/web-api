<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator as Paginator;
use Illuminate\Support\Facades\Notification;
use Modules\IndustrialEam\Application\Contracts\SpareStockGateway;
use Modules\IndustrialEam\Domain\Enums\SpareHealth;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamCriticalSpare;
use Modules\IndustrialEam\Models\EamWorkOrderPart;
use Modules\IndustrialEam\Notifications\CriticalSpareLowStockNotification;

/**
 * MRO critical spare parts: the configuration per asset (minimum stock, reorder quantity, lead time), the stock status (on hand, reserved by the open work
 * orders, available), the reorder alerts and the low stock notification raised when a reservation or a consumption takes a part to its minimum.
 */
final class SpareService
{
    public function __construct(private readonly SpareStockGateway $stock, private readonly MaintenanceRecipients $recipients) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, array<string, mixed>>
     */
    public function paginate(array $filters, int $perPage, int $page = 1): LengthAwarePaginator
    {
        $rows = $this->rows($filters);
        $total = count($rows);

        return new Paginator(array_slice($rows, ($page - 1) * $perPage, $perPage), $total, $perPage, $page);
    }

    /**
     * Configurations below the minimum stock (critical parts only).
     *
     * @return list<array<string, mixed>>
     */
    public function alerts(): array
    {
        return $this->rows(['only_low' => true, 'critical_only' => true]);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return list<array<string, mixed>>
     */
    public function rows(array $filters = []): array
    {
        $configs = EamCriticalSpare::query()
            ->with('asset:id,asset_code,name')
            ->when(isset($filters['asset_id']), static fn (Builder $query) => $query->where('asset_id', $filters['asset_id']))
            ->when(filter_var($filters['critical_only'] ?? false, FILTER_VALIDATE_BOOLEAN), static fn (Builder $query) => $query->where('is_critical_spare', true))
            ->orderBy('created_at')
            ->get();

        $itemIds = $configs->pluck('warehouse_item_id')->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all();
        $items = $this->stock->describe($itemIds);
        $onHand = $this->stock->onHand($itemIds);
        $reserved = $this->reserved($itemIds);

        $rows = [];

        foreach ($configs as $config) {
            $itemId = (string) $config->warehouse_item_id;
            $hand = $onHand[$itemId] ?? 0.0;
            $held = $reserved[$itemId] ?? 0.0;
            $available = round($hand - $held, 3);
            $health = SpareHealth::classify($available, $config->min_stock_threshold);

            $row = [
                'id' => (string) $config->id,
                'asset_id' => (string) $config->asset_id,
                'asset_code' => $config->asset?->asset_code,
                'asset_name' => $config->asset?->name,
                'warehouse_item_id' => $itemId,
                'item_name' => $items[$itemId]['name'] ?? null,
                'sku' => $items[$itemId]['sku'] ?? null,
                'min_stock_threshold' => $config->min_stock_threshold,
                'reorder_qty' => $config->reorder_qty,
                'lead_time_days' => $config->lead_time_days,
                'is_critical_spare' => $config->is_critical_spare,
                'on_hand' => $hand,
                'reserved_qty' => $held,
                'available_qty' => $available,
                'health' => $health->value,
                'reorder_status' => $health === SpareHealth::Ok ? 'none' : 'reorder_needed',
            ];

            if (filter_var($filters['only_low'] ?? false, FILTER_VALIDATE_BOOLEAN) && $health === SpareHealth::Ok) {
                continue;
            }

            if (isset($filters['health']) && $filters['health'] !== $health->value) {
                continue;
            }

            $rows[] = $row;
        }

        return $rows;
    }

    /**
     * @return array<string, mixed>
     */
    public function find(string $id): array
    {
        $config = EamCriticalSpare::query()->findOrFail($id);
        $rows = $this->rows(['asset_id' => $config->asset_id]);

        foreach ($rows as $row) {
            if ($row['id'] === (string) $config->id) {
                return $row;
            }
        }

        throw EamRuleViolation::because('spare_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    public function create(array $data, ?string $userId): array
    {
        EamAsset::query()->findOrFail($data['asset_id']);

        $existing = EamCriticalSpare::withTrashed()->where('asset_id', $data['asset_id'])->where('warehouse_item_id', $data['warehouse_item_id'])->first();

        if ($existing instanceof EamCriticalSpare && ! $existing->trashed()) {
            throw EamRuleViolation::because('spare_already_configured', [], 409);
        }

        $values = [
            'min_stock_threshold' => $data['min_stock_threshold'],
            'reorder_qty' => $data['reorder_qty'] ?? 0,
            'lead_time_days' => $data['lead_time_days'] ?? 0,
            'is_critical_spare' => $data['is_critical_spare'] ?? true,
        ];

        if ($existing instanceof EamCriticalSpare) {
            // The configuration was removed before: bring it back (the unique key covers removed rows).
            $existing->restore();
            $existing->forceFill($values + ['last_alert_at' => null, 'updated_by' => $userId])->save();
            $config = $existing;
        } else {
            $config = EamCriticalSpare::query()->create(['asset_id' => $data['asset_id'], 'warehouse_item_id' => $data['warehouse_item_id'], 'created_by' => $userId] + $values);
        }

        return $this->find((string) $config->id);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    public function update(string $id, array $data, ?string $userId): array
    {
        $config = EamCriticalSpare::query()->findOrFail($id);
        $config->fill(array_intersect_key($data, array_flip(['min_stock_threshold', 'reorder_qty', 'lead_time_days', 'is_critical_spare'])) + ['updated_by' => $userId])->save();

        return $this->find($id);
    }

    public function delete(string $id): void
    {
        EamCriticalSpare::query()->findOrFail($id)->delete();
    }

    /**
     * Quantity reserved for the open work orders, per item.
     *
     * @param  list<string>  $itemIds
     * @return array<string, float>
     */
    public function reserved(array $itemIds): array
    {
        if ($itemIds === []) {
            return [];
        }

        $open = array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isOpen()));
        $reserved = [];

        $parts = EamWorkOrderPart::query()
            ->whereIn('warehouse_item_id', $itemIds)
            ->where('reserved_qty', '>', 0)
            ->whereHas('workOrder', static fn (Builder $query) => $query->whereIn('status', $open))
            ->get(['warehouse_item_id', 'reserved_qty']);

        foreach ($parts as $part) {
            $reserved[(string) $part->warehouse_item_id] = ($reserved[(string) $part->warehouse_item_id] ?? 0.0) + $part->reserved_qty;
        }

        return $reserved;
    }

    /**
     * Raises one low stock notification (per cooldown) for every critical configuration of the given items that is at or under its minimum.
     *
     * @param  list<string>  $itemIds
     * @return int notifications raised
     */
    public function checkLowStock(array $itemIds): int
    {
        if ($itemIds === []) {
            return 0;
        }

        $cooldown = now()->subHours((int) config('eam.low_stock_alert_cooldown_hours', 12));
        $raised = 0;
        $configs = EamCriticalSpare::query()->with('asset:id,asset_code,responsible_user_id')->where('is_critical_spare', true)->whereIn('warehouse_item_id', $itemIds)->get();

        if ($configs->isEmpty()) {
            return 0;
        }

        $ids = $configs->pluck('warehouse_item_id')->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all();
        $items = $this->stock->describe($ids);
        $onHand = $this->stock->onHand($ids);
        $reserved = $this->reserved($ids);

        foreach ($configs as $config) {
            $itemId = (string) $config->warehouse_item_id;
            $available = round(($onHand[$itemId] ?? 0.0) - ($reserved[$itemId] ?? 0.0), 3);

            if (SpareHealth::classify($available, $config->min_stock_threshold) === SpareHealth::Ok) {
                continue;
            }

            if ($config->last_alert_at !== null && $config->last_alert_at->greaterThan($cooldown)) {
                continue;
            }

            $users = $this->recipients->resolve([$config->asset?->responsible_user_id]);

            if ($users->isNotEmpty()) {
                Notification::send($users, new CriticalSpareLowStockNotification(
                    assetCode: (string) $config->asset?->asset_code,
                    itemName: $items[$itemId]['name'] ?? $itemId,
                    itemSku: $items[$itemId]['sku'] ?? '',
                    available: $available,
                    minimum: $config->min_stock_threshold,
                    reorderQuantity: $config->reorder_qty,
                ));
            }

            $config->forceFill(['last_alert_at' => now()])->save();
            $raised++;
        }

        return $raised;
    }
}
