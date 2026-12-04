<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * Tire deposits: search, find and the guarded status machine (the transitions are decided by the DepositStatus enum, never by the caller).
 */
final class TireDepositService
{
    public function __construct(private readonly Clock $clock)
    {
    }

    /**
     * @param  array<string, mixed>  $filters  q (plate, deposit code, brand, size), status, season_type, vehicle_id, customer_id, active (1 = in the warehouse)
     * @return LengthAwarePaginator<int, TireDeposit>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = TireDeposit::query()->with(['vehicle', 'customer']);

        if (filled($filters['q'] ?? null)) {
            $term = '%'.mb_strtolower(trim((string) $filters['q'])).'%';
            $plate = '%'.mb_strtolower(LookupKey::normalize((string) $filters['q'])).'%';
            $query->where(static fn (Builder $inner) => $inner
                ->whereRaw('LOWER(deposit_code) LIKE ?', [$term])
                ->orWhereRaw('LOWER(tire_brand) LIKE ?', [$term])
                ->orWhereRaw('LOWER(tire_size) LIKE ?', [$term])
                ->orWhereHas('vehicle', static fn (Builder $vehicle) => $vehicle->whereRaw('LOWER(license_plate) LIKE ?', [$plate])));
        }

        foreach (['status', 'season_type', 'vehicle_id', 'customer_id'] as $column) {
            if (filled($filters[$column] ?? null)) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        if (filter_var($filters['active'] ?? false, FILTER_VALIDATE_BOOLEAN)) {
            $query->whereIn('status', DepositStatus::occupyingValues());
        }

        return $query->orderByDesc('checked_in_at')->paginate($perPage);
    }

    public function find(string $id): TireDeposit
    {
        return TireDeposit::query()->with(['vehicle', 'customer', 'tariff'])->findOrFail($id);
    }

    /**
     * A cancelled picking: the set goes back to the rack (picking_requested or prepared_for_bay -> checked_in).
     */
    public function returnToRack(string $id): TireDeposit
    {
        return $this->transition($id, DepositStatus::CHECKED_IN, static function (TireDeposit $deposit): void {
            $deposit->picking_requested_at = null;
            $deposit->picking_due_at = null;
            $deposit->picking_work_order_id = null;
            $deposit->prepared_at = null;
        }, true);
    }

    /**
     * A set that is not collected is disposed of (checked_in -> disposed) and frees its bin.
     */
    public function dispose(string $id): TireDeposit
    {
        return $this->transition($id, DepositStatus::DISPOSED, static function (TireDeposit $deposit, CarbonImmutable $now): void {
            $deposit->checked_out_at = $now;
        });
    }

    /**
     * Moves the deposit to the target status under a row lock; the optional callback sets the columns of the new status. A deposit already in the target
     * status is returned unchanged when `idempotent` is true (a repeated request does not fail).
     *
     * @param  callable(TireDeposit, CarbonImmutable): void|null  $apply
     *
     * @throws WorkshopTireShopException deposit_invalid_transition
     */
    public function transition(string $id, DepositStatus $target, ?callable $apply = null, bool $idempotent = false): TireDeposit
    {
        return DB::transaction(function () use ($id, $target, $apply, $idempotent): TireDeposit {
            $deposit = TireDeposit::query()->lockForUpdate()->findOrFail($id);

            if ($idempotent && $deposit->status === $target) {
                return $deposit;
            }

            if (! $deposit->status->canTransitionTo($target)) {
                throw WorkshopTireShopException::because('deposit_invalid_transition', ['from' => $deposit->status->value, 'to' => $target->value], 409);
            }

            $deposit->status = $target;

            if ($apply !== null) {
                $apply($deposit, $this->clock->now());
            }

            $deposit->save();

            return $deposit;
        });
    }
}
