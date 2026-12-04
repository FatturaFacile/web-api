<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Domain\Contracts\WorkOrderStockGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\WorkOrder;
use Modules\WorkshopTireShop\Models\WorkOrderLaborLine;
use Modules\WorkshopTireShop\Models\WorkOrderPartLine;

/**
 * Work orders: search, find, the lines and their stock (reserved while the order holds its resources, issued when the work is completed) and the guarded
 * status machine. Writes run inside the transaction of the caller or open their own.
 */
final class WorkOrderService
{
    public const string NOT_PREPARED = 'tire_readiness.not_prepared';

    public function __construct(
        private readonly WorkOrderStockGateway $stock,
        private readonly CompanyContext $company,
        private readonly TireReadinessService $readiness,
    ) {
    }

    /**
     * @param  array<string, mixed>  $filters  q (order number, plate), status, vehicle_id, customer_id, bay_id, from, to (scheduled window)
     * @return LengthAwarePaginator<int, WorkOrder>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = WorkOrder::query()->with(['vehicle', 'customer']);

        if (filled($filters['q'] ?? null)) {
            $term = '%'.mb_strtolower(trim((string) $filters['q'])).'%';
            $plate = '%'.mb_strtolower(LookupKey::normalize((string) $filters['q'])).'%';
            $query->where(static fn (Builder $inner) => $inner
                ->whereRaw('LOWER(order_number) LIKE ?', [$term])
                ->orWhereHas('vehicle', static fn (Builder $vehicle) => $vehicle->whereRaw('LOWER(license_plate) LIKE ?', [$plate])));
        }

        foreach (['status', 'vehicle_id', 'customer_id', 'bay_id'] as $column) {
            if (filled($filters[$column] ?? null)) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        if (filled($filters['from'] ?? null)) {
            $query->where('scheduled_end', '>=', (string) $filters['from']);
        }

        if (filled($filters['to'] ?? null)) {
            $query->where('scheduled_start', '<=', (string) $filters['to']);
        }

        return $query->orderByDesc('scheduled_start')->orderByDesc('created_at')->paginate($perPage);
    }

    public function find(string $id): WorkOrder
    {
        return WorkOrder::query()->with(['vehicle', 'customer', 'courtesyCar', 'laborLines', 'partLines'])->findOrFail($id);
    }

    /**
     * Replaces the labour lines and/or the part lines when their key is present in the data (the stock reservations of replaced part lines are released).
     *
     * @param  array<string, mixed>  $data
     */
    public function replaceLines(WorkOrder $order, array $data): void
    {
        $vat = $this->company->vatRate($order->country_code);

        if (array_key_exists('labor_lines', $data)) {
            WorkOrderLaborLine::query()->where('work_order_id', $order->id)->forceDelete();

            foreach (array_values((array) $data['labor_lines']) as $index => $line) {
                $labor = new WorkOrderLaborLine;
                $labor->fill([
                    'work_order_id' => (string) $order->id,
                    'labor_guide_code' => $line['labor_guide_code'] ?? null,
                    'description' => (string) $line['description'],
                    'hours' => (string) $line['hours'],
                    'hourly_rate' => (string) $line['hourly_rate'],
                    'vat_rate' => (string) ($line['vat_rate'] ?? $vat),
                    'technician_user_id' => $line['technician_user_id'] ?? null,
                    'position' => $index,
                ]);
                $labor->save();
            }
        }

        if (array_key_exists('part_lines', $data)) {
            foreach (WorkOrderPartLine::query()->where('work_order_id', $order->id)->get() as $old) {
                if ($old->stock_reservation_ref !== null) {
                    $this->stock->release($old->stock_reservation_ref);
                }
            }

            WorkOrderPartLine::query()->where('work_order_id', $order->id)->forceDelete();

            foreach (array_values((array) $data['part_lines']) as $index => $line) {
                $isTire = (bool) ($line['is_tire'] ?? false);
                $part = new WorkOrderPartLine;
                $part->fill([
                    'work_order_id' => (string) $order->id,
                    'product_id' => $line['product_id'] ?? null,
                    'sku' => $line['sku'] ?? null,
                    'description' => (string) $line['description'],
                    'quantity' => (string) $line['quantity'],
                    'unit_price' => (string) $line['unit_price'],
                    'vat_rate' => (string) ($line['vat_rate'] ?? $vat),
                    'is_tire' => $isTire,
                    'is_new_tire' => (bool) ($line['is_new_tire'] ?? true),
                    'tire_weight_kg' => $isTire ? (string) $line['tire_weight_kg'] : null,
                    'tire_category' => $isTire ? (string) $line['tire_category'] : null,
                    'batch_lot' => $line['batch_lot'] ?? null,
                    'position' => $index,
                ]);
                $part->save();
            }
        }
    }

    /**
     * Reserves the stock of the part lines while the order holds its resources and releases it when it does not (draft, cancelled). Untracked products and
     * lines without a product never move stock.
     */
    public function syncReservations(WorkOrder $order): void
    {
        $holds = $order->status->holdsResources();

        foreach (WorkOrderPartLine::query()->where('work_order_id', $order->id)->whereNotNull('product_id')->get() as $line) {
            if ($line->stock_movement_ref !== null || ! $this->stock->isTracked((string) $line->product_id)) {
                continue;
            }

            if ($holds && $line->stock_reservation_ref === null) {
                $line->stock_reservation_ref = $this->stock->reserve((string) $line->product_id, (string) $line->quantity, (string) $line->id);
                $line->save();
            } elseif (! $holds && $line->stock_reservation_ref !== null) {
                $this->stock->release($line->stock_reservation_ref);
                $line->stock_reservation_ref = null;
                $line->save();
            }
        }
    }

    /**
     * Moves the work order to a status under a row lock. Returns the order and the warnings (a tire change checked in without its set prepared warns, it
     * does not fail).
     *
     * @return array{order: WorkOrder, warnings: list<array<string, mixed>>}
     *
     * @throws WorkshopTireShopException work_order_invalid_transition, use_invoice_conversion, work_order_needs_schedule
     */
    public function transition(string $id, WorkOrderStatus $target): array
    {
        return DB::transaction(function () use ($id, $target): array {
            $order = WorkOrder::query()->lockForUpdate()->findOrFail($id);

            if ($target === WorkOrderStatus::INVOICED) {
                throw WorkshopTireShopException::because('use_invoice_conversion');
            }

            if (! $order->status->canTransitionTo($target)) {
                throw WorkshopTireShopException::because('work_order_invalid_transition', ['from' => $order->status->value, 'to' => $target->value], 409);
            }

            if ($target === WorkOrderStatus::BOOKED && ($order->bay_id === null || $order->scheduled_start === null || $order->scheduled_end === null)) {
                throw WorkshopTireShopException::because('work_order_needs_schedule');
            }

            $warnings = [];
            $order->status = $target;
            $order->save();

            if ($target === WorkOrderStatus::COMPLETED) {
                $this->issueStock($order);
            } else {
                $this->syncReservations($order);
            }

            if ($target === WorkOrderStatus::BOOKED && $order->service_kind === BayType::TIRE_CHANGE) {
                $this->readiness->ensurePicking($order);
            }

            if ($target === WorkOrderStatus::CHECKED_IN && $order->service_kind === BayType::TIRE_CHANGE) {
                $deposit = $this->readiness->depositFor($order);

                if ($deposit instanceof TireDeposit && $deposit->status !== DepositStatus::PREPARED_FOR_BAY) {
                    $warnings[] = ['code' => self::NOT_PREPARED, 'severity' => 'warning', 'deposit_code' => $deposit->deposit_code, 'deposit_status' => $deposit->status->value];
                }
            }

            return ['order' => $this->find((string) $order->id), 'warnings' => $warnings];
        });
    }

    /**
     * Issues the stock of the part lines (the reservation is released first) when the work is completed.
     */
    private function issueStock(WorkOrder $order): void
    {
        foreach (WorkOrderPartLine::query()->where('work_order_id', $order->id)->whereNotNull('product_id')->get() as $line) {
            if ($line->stock_movement_ref !== null || ! $this->stock->isTracked((string) $line->product_id)) {
                continue;
            }

            $line->stock_movement_ref = $this->stock->issue((string) $line->product_id, (string) $line->quantity, (string) $order->id, $line->stock_reservation_ref);
            $line->stock_reservation_ref = null;
            $line->save();
        }
    }
}
