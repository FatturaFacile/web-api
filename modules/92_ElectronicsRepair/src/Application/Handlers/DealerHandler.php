<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ElectronicsRepair\Application\Services\NumberSequence;
use Modules\ElectronicsRepair\Domain\Enums\DealerOrderStatus;
use Modules\ElectronicsRepair\Domain\Enums\DealerServiceType;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Domain\Services\DealerPriceResolver;
use Modules\ElectronicsRepair\Models\DealerAccount;
use Modules\ElectronicsRepair\Models\DealerOrder;

/**
 * Partner repair shops: accounts with a price tier, Level 3 board repair orders priced from the B2B list and the monthly cumulative billing.
 */
final class DealerHandler
{
    public function __construct(private readonly NumberSequence $numbers, private readonly DealerPriceResolver $prices) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveAccount(array $data, ?string $id = null): DealerAccount
    {
        $account = $id === null ? new DealerAccount : DealerAccount::query()->findOrFail($id);
        $account->fill(array_intersect_key($data, array_flip(['contact_id', 'name', 'vat_number', 'email', 'phone', 'price_tier', 'discount_percent', 'currency', 'is_active', 'notes'])))->save();
        $account->refresh();

        return $account;
    }

    /**
     * @throws RepairException dealer_has_open_orders
     */
    public function deleteAccount(string $id): void
    {
        $account = DealerAccount::query()->findOrFail($id);

        if ($account->orders()->where('status', '!=', DealerOrderStatus::BILLED->value)->exists()) {
            throw RepairException::because('dealer_has_open_orders');
        }

        $account->delete();
    }

    /**
     * @param  array<string, mixed>  $data  service_type, device_label, serial_or_imei, fault_description
     *
     * @throws RepairException dealer_inactive
     */
    public function submitOrder(string $dealerId, array $data): DealerOrder
    {
        $dealer = DealerAccount::query()->findOrFail($dealerId);

        if (! $dealer->is_active) {
            throw RepairException::because('dealer_inactive');
        }

        $service = DealerServiceType::from((string) $data['service_type']);

        return DB::transaction(fn (): DealerOrder => DealerOrder::query()->create([
            'dealer_account_id' => $dealer->id,
            'order_number' => $this->numbers->next(DealerOrder::class, 'order_number', 'DO'),
            'service_type' => $service->value,
            'device_label' => (string) $data['device_label'],
            'serial_or_imei' => $data['serial_or_imei'] ?? null,
            'fault_description' => $data['fault_description'] ?? null,
            'list_price' => $this->prices->listPrice($service),
            'price' => $this->prices->price($service, $dealer->price_tier, (float) $dealer->discount_percent),
            'currency' => $dealer->currency,
            'status' => DealerOrderStatus::SUBMITTED->value,
        ]));
    }

    /**
     * @throws RepairException order_not_found, order_billed, status_change_refused
     */
    public function setOrderStatus(string $orderId, DealerOrderStatus $status): DealerOrder
    {
        $order = DealerOrder::query()->find($orderId) ?? throw RepairException::because('order_not_found', [], 404);

        if ($order->status === DealerOrderStatus::BILLED) {
            throw RepairException::because('order_billed');
        }

        if ($status === DealerOrderStatus::BILLED) {
            throw RepairException::because('status_change_refused', ['from' => $order->status->value, 'to' => $status->value]);
        }

        $order->forceFill(['status' => $status->value])->save();

        return $order;
    }

    /**
     * The completed, not yet billed orders of a month, per dealer, with the totals of the cumulative invoice.
     *
     * @return list<array<string, mixed>>
     */
    public function billingExport(string $month, ?string $dealerId): array
    {
        $start = Carbon::createFromFormat('Y-m', $month)->startOfMonth();
        $orders = DealerOrder::query()->with('dealer')
            ->where('status', DealerOrderStatus::COMPLETED->value)
            ->whereBetween('updated_at', [$start, $start->copy()->endOfMonth()])
            ->when($dealerId, static fn ($query, string $id) => $query->where('dealer_account_id', $id))
            ->orderBy('order_number')->get();

        return $orders->groupBy('dealer_account_id')->map(static fn ($group): array => [
            'dealer_id' => (string) $group->first()->dealer_account_id,
            'dealer_name' => (string) $group->first()->dealer?->name,
            'vat_number' => $group->first()->dealer?->vat_number,
            'currency' => (string) $group->first()->currency,
            'month' => $month,
            'order_count' => $group->count(),
            'total' => number_format((float) $group->sum(static fn (DealerOrder $order): float => (float) $order->price), 2, '.', ''),
            'lines' => $group->map(static fn (DealerOrder $order): array => [
                'order_id' => $order->id, 'order_number' => $order->order_number, 'service_type' => $order->service_type->value,
                'device_label' => $order->device_label, 'price' => $order->price,
            ])->values()->all(),
        ])->values()->all();
    }

    /**
     * Marks the orders of a dealer and month as billed once the cumulative invoice is out.
     *
     * @return int number of orders closed
     */
    public function markBilled(string $dealerId, string $month): int
    {
        $start = Carbon::createFromFormat('Y-m', $month)->startOfMonth();

        return DealerOrder::query()->where('dealer_account_id', $dealerId)->where('status', DealerOrderStatus::COMPLETED->value)
            ->whereBetween('updated_at', [$start, $start->copy()->endOfMonth()])
            ->update(['status' => DealerOrderStatus::BILLED->value, 'billing_month' => $month, 'billed_at' => Carbon::now()]);
    }
}
