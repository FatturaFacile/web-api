<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\LedgerKind;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

/**
 * Prepaid-hours (Monte Ore) service contracts: creation with the defaults of the vertical, life cycle (activate, cancel, expire, renew with rollover) and search.
 * The balance itself only moves through the hour ledger.
 */
final class ContractService
{
    private const array FIELDS = [
        'customer_id', 'sla_policy_matrix_id', 'service_contract_id', 'name', 'starts_on', 'ends_on', 'min_hours_threshold', 'increment_minutes', 'grace_minutes',
        'multiplier_mode', 'band_multipliers', 'priority_multipliers', 'business_hours', 'timezone', 'holiday_country', 'holiday_region', 'rollover_policy',
        'rollover_cap_hours', 'auto_renewal_proposal', 'renewal_pack_hours', 'renewal_hourly_rate', 'renewal_tax_rate', 'monthly_fee', 'hourly_rate', 'currency',
        'financial_links', 'notes',
    ];

    public function __construct(private readonly RenewalService $renewals) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MspContract>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        return MspContract::query()
            ->with(['customer', 'slaMatrix'])
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['customer_id']), static fn (Builder $query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->when(! empty($filters['search']), static function (Builder $query) use ($filters): void {
                $term = '%'.strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(contract_number) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
            })
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @throws MspException contract_not_found
     */
    public function find(string $id): MspContract
    {
        return MspContract::query()->with(['customer', 'slaMatrix'])->find($id) ?? throw MspException::because('contract_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): MspContract
    {
        $this->assertDates($data);

        return DB::transaction(function () use ($data, $userId): MspContract {
            $defaults = (array) config('msp_operations.contract_defaults');
            $payload = Arr::only($data, self::FIELDS) + [
                'increment_minutes' => $defaults['increment_minutes'],
                'grace_minutes' => $defaults['grace_minutes'],
                'multiplier_mode' => $defaults['multiplier_mode'],
                'timezone' => $defaults['timezone'],
                'holiday_country' => $defaults['holiday_country'],
                'renewal_tax_rate' => $defaults['renewal_tax_rate'],
            ];
            $payload['band_multipliers'] = [...(array) $defaults['band_multipliers'], ...(array) ($data['band_multipliers'] ?? [])];
            $payload['priority_multipliers'] = [...(array) $defaults['priority_multipliers'], ...(array) ($data['priority_multipliers'] ?? [])];
            $payload['business_hours'] = $data['business_hours'] ?? $defaults['business_hours'];
            $hours = Decimal::hours((string) ($data['purchased_hours'] ?? '0'));

            $contract = MspContract::query()->create($payload + [
                'contract_number' => ! empty($data['contract_number']) ? (string) $data['contract_number'] : $this->nextNumber(),
                'status' => ContractStatus::DRAFT,
                'purchased_hours' => $hours,
                'created_by' => $userId,
            ]);

            if (Decimal::isPositive($hours)) {
                $this->openingEntry($contract, $hours, LedgerKind::TOP_UP, $userId);
            }

            return $contract->refresh();
        });
    }

    /**
     * The rules of a contract change; the purchased hours move only through top-ups.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): MspContract
    {
        $contract = $this->find($id);
        $this->assertDates($data + ['starts_on' => $contract->starts_on->toDateString(), 'ends_on' => $contract->ends_on?->toDateString()]);
        $contract->fill(Arr::only($data, self::FIELDS) + ['updated_by' => $userId])->save();

        return $contract->refresh();
    }

    public function activate(string $id, ?string $userId): MspContract
    {
        $contract = $this->find($id);

        if ($contract->status !== ContractStatus::DRAFT) {
            throw MspException::because('contract_not_active', ['status' => $contract->status->value]);
        }

        $contract->forceFill(['status' => ContractStatus::ACTIVE, 'updated_by' => $userId])->save();

        return $contract->refresh();
    }

    public function cancel(string $id, ?string $reason, ?string $userId): MspContract
    {
        $contract = $this->find($id);

        if (in_array($contract->status, [ContractStatus::CANCELLED, ContractStatus::EXPIRED], true)) {
            throw MspException::because('contract_not_active', ['status' => $contract->status->value]);
        }

        $links = (array) $contract->financial_links;
        $links['cancellation'] = ['reason' => $reason, 'at' => now()->toIso8601String(), 'by' => $userId];
        $contract->forceFill(['status' => ContractStatus::CANCELLED, 'ends_on' => $contract->ends_on ?? now()->toDateString(), 'financial_links' => $links, 'updated_by' => $userId])->save();

        return $contract->refresh();
    }

    /**
     * Only a draft contract (never used) can be deleted; anything else is cancelled so its ledger stays.
     */
    public function delete(string $id, ?string $userId): void
    {
        $contract = $this->find($id);

        if ($contract->status !== ContractStatus::DRAFT || TicketTimeDeduction::query()->where('msp_contract_id', $contract->id)->where('kind', '!=', LedgerKind::TOP_UP->value)->exists()) {
            throw MspException::because('contract_not_deletable');
        }

        $contract->forceFill(['deleted_by' => $userId])->save();
        $contract->delete();
    }

    /**
     * Renews a contract: a new contract with the same rules starts, the unused hours roll over under the rollover policy and the rest lapses on the old one.
     *
     * @param  array<string, mixed>  $data  starts_on, ends_on, purchased_hours and optionally the rules to change
     *
     * @throws MspException contract_not_renewable
     */
    public function renew(string $id, array $data, ?string $userId): MspContract
    {
        $old = $this->find($id);

        if (in_array($old->status, [ContractStatus::DRAFT, ContractStatus::CANCELLED], true)) {
            throw MspException::because('contract_not_renewable');
        }

        return DB::transaction(function () use ($old, $data, $userId): MspContract {
            $carry = $this->renewals->rolloverOf($old);
            $remaining = Decimal::max($old->balanceHours(), '0');
            $lapsed = Decimal::sub($remaining, $carry, 4);

            if (Decimal::isPositive($remaining)) {
                // The whole remaining balance leaves the old contract: the carried part moves to the new one, the rest lapses.
                $this->closeOutEntry($old, $remaining, Decimal::isPositive($carry) ? LedgerKind::ROLLOVER : LedgerKind::EXPIRY, $userId);
            }

            $old->forceFill(['status' => ContractStatus::EXPIRED, 'updated_by' => $userId])->save();

            $inherited = Arr::only($old->getAttributes(), array_diff(self::FIELDS, ['name', 'starts_on', 'ends_on', 'financial_links']));
            $new = MspContract::query()->create([
                ...$this->decode($inherited),
                ...Arr::only($data, self::FIELDS),
                'name' => (string) ($data['name'] ?? $old->name),
                'contract_number' => $this->nextNumber(),
                'status' => ContractStatus::ACTIVE,
                'purchased_hours' => Decimal::hours((string) ($data['purchased_hours'] ?? '0')),
                'rollover_hours' => $carry,
                'financial_links' => ['renews' => (string) $old->id, 'lapsed_hours' => $lapsed],
                'created_by' => $userId,
            ]);

            if (Decimal::isPositive($carry)) {
                TicketTimeDeduction::query()->create([
                    'msp_contract_id' => (string) $new->id, 'kind' => LedgerKind::ROLLOVER, 'worked_at' => now(), 'credited_hours' => $carry,
                    'balance_after' => $new->balanceHours(), 'reason' => 'rollover:'.$old->contract_number, 'created_by' => $userId,
                ]);
            }

            if (Decimal::isPositive(Decimal::hours((string) ($data['purchased_hours'] ?? '0')))) {
                $this->openingEntry($new, Decimal::hours((string) $data['purchased_hours']), LedgerKind::TOP_UP, $userId);
            }

            return $new->refresh();
        });
    }

    /**
     * Daily maintenance: a contract past its end date expires; the hours that cannot roll over lapse with an expiry entry.
     *
     * @return int contracts expired
     */
    public function expireDue(): int
    {
        $count = 0;

        foreach (MspContract::query()->whereIn('status', [ContractStatus::ACTIVE->value, ContractStatus::DEPLETED->value])->whereNotNull('ends_on')->whereDate('ends_on', '<', CarbonImmutable::today()->toDateString())->get() as $contract) {
            DB::transaction(function () use ($contract): void {
                $remaining = Decimal::max($contract->balanceHours(), '0');

                if (Decimal::isPositive($remaining) && $contract->rollover_policy->value === 'none') {
                    $this->closeOutEntry($contract, $remaining, LedgerKind::EXPIRY, null);
                }

                $contract->forceFill(['status' => ContractStatus::EXPIRED])->save();
            });
            $count++;
        }

        return $count;
    }

    private function openingEntry(MspContract $contract, string $hours, LedgerKind $kind, ?string $userId): void
    {
        TicketTimeDeduction::query()->create([
            'msp_contract_id' => (string) $contract->id, 'kind' => $kind, 'worked_at' => now(), 'credited_hours' => $hours,
            'balance_after' => $contract->balanceHours(), 'reason' => 'pack', 'idempotency_key' => 'opening:'.$contract->id, 'created_by' => $userId,
        ]);
    }

    /**
     * A ledger entry that takes the remaining hours off a contract that ends (rollover to the next one, or expiry).
     */
    private function closeOutEntry(MspContract $contract, string $hours, LedgerKind $kind, ?string $userId): void
    {
        $contract->consumed_hours = Decimal::add((string) ($contract->getAttributes()['consumed_hours'] ?? '0'), $hours, 4);
        $contract->save();

        TicketTimeDeduction::query()->create([
            'msp_contract_id' => (string) $contract->id, 'kind' => $kind, 'worked_at' => now(), 'deducted_hours' => $hours,
            'balance_after' => $contract->balanceHours(), 'reason' => $kind->value, 'created_by' => $userId,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertDates(array $data): void
    {
        if (! empty($data['starts_on']) && ! empty($data['ends_on']) && CarbonImmutable::parse((string) $data['ends_on'])->lessThan(CarbonImmutable::parse((string) $data['starts_on']))) {
            throw MspException::because('contract_dates_invalid');
        }
    }

    private function nextNumber(): string
    {
        $year = now()->format('Y');
        $sequence = MspContract::withTrashed()->where('contract_number', 'like', 'MSP-'.$year.'-%')->count() + 1;

        do {
            $number = sprintf('MSP-%s-%04d', $year, $sequence++);
        } while (MspContract::withTrashed()->where('contract_number', $number)->exists());

        return $number;
    }

    /**
     * Raw attributes of a contract back to values the model accepts (JSON columns come out as strings).
     *
     * @param  array<string, mixed>  $attributes
     * @return array<string, mixed>
     */
    private function decode(array $attributes): array
    {
        foreach (['band_multipliers', 'priority_multipliers', 'business_hours'] as $json) {
            if (isset($attributes[$json]) && is_string($attributes[$json])) {
                $attributes[$json] = json_decode($attributes[$json], true);
            }
        }

        return $attributes;
    }
}
