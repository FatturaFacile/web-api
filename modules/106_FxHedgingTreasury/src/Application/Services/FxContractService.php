<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Enums\AllocationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\FxContractRepository;
use Modules\FxHedgingTreasury\Models\AccountingEntry;
use Modules\FxHedgingTreasury\Models\ContractAllocation;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;
use Modules\FxHedgingTreasury\Models\Valuation;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Lifecycle of the FX derivative contracts: creation with the instrument rules, activation (a hedge needs its documentation), cancellation, expiry,
 * and the readers of allocations, valuations and generated entries.
 */
final readonly class FxContractService
{
    public function __construct(
        private TenantProfile $profile,
        private FxContractRepository $contracts,
        private ComplianceStrategyResolver $strategies,
        private HedgingLedgerPoster $poster,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, FxHedgingDerivativeContract>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->contracts->paginate($filters, $perPage);
    }

    public function find(string $id): FxHedgingDerivativeContract
    {
        return $this->contracts->find($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): FxHedgingDerivativeContract
    {
        $jurisdiction = $this->profile->jurisdiction();

        if (! $this->strategies->supports($jurisdiction)) {
            throw FxHedgingException::because('unsupported_jurisdiction', ['jurisdiction' => $jurisdiction]);
        }

        $attributes = $this->normalise($data);

        return DB::transaction(function () use ($attributes, $jurisdiction, $actorId): FxHedgingDerivativeContract {
            $attributes['contract_code'] ??= $this->nextCode();

            if ($this->contracts->codeExists((string) $attributes['contract_code'])) {
                throw FxHedgingException::because('contract_code_taken', ['code' => (string) $attributes['contract_code']], 409);
            }

            return FxHedgingDerivativeContract::query()->create($attributes + [
                'status' => ContractStatus::Draft->value,
                'jurisdiction' => $jurisdiction,
                'reporting_currency' => $this->profile->reportingCurrency(),
                'created_by' => $actorId,
            ]);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): FxHedgingDerivativeContract
    {
        $contract = $this->contracts->find($id);

        if ($contract->status !== ContractStatus::Draft) {
            throw FxHedgingException::because('contract_not_editable', ['status' => $contract->status->value]);
        }

        $merged = array_merge($this->contractData($contract), $data);
        $attributes = $this->normalise($merged);

        if (isset($attributes['contract_code']) && $attributes['contract_code'] !== $contract->contract_code && $this->contracts->codeExists((string) $attributes['contract_code'])) {
            throw FxHedgingException::because('contract_code_taken', ['code' => (string) $attributes['contract_code']], 409);
        }

        $contract->forceFill($attributes)->save();

        return $contract->refresh();
    }

    /**
     * @throws FxHedgingException hedge_documentation_required, contract_not_draft
     */
    public function activate(string $id): FxHedgingDerivativeContract
    {
        $contract = $this->contracts->find($id);

        if ($contract->status !== ContractStatus::Draft) {
            throw FxHedgingException::because('contract_not_draft', ['status' => $contract->status->value]);
        }

        if ($contract->hedge_purpose !== HedgePurpose::SpeculativeNonHedge && trim((string) $contract->hedged_item_description) === '') {
            throw FxHedgingException::because('hedge_documentation_required');
        }

        $contract->forceFill(['status' => ContractStatus::Active->value])->save();

        return $contract;
    }

    /**
     * @throws FxHedgingException contract_has_settlements, contract_not_cancellable
     */
    public function cancel(string $id): FxHedgingDerivativeContract
    {
        return DB::transaction(function () use ($id): FxHedgingDerivativeContract {
            $contract = $this->contracts->find($id, lock: true);

            if (! in_array($contract->status, [ContractStatus::Draft, ContractStatus::Active, ContractStatus::PartiallyAllocated], true)) {
                throw FxHedgingException::because('contract_not_cancellable', ['status' => $contract->status->value]);
            }

            if (Dec::isPositive((string) $contract->settled_notional)) {
                throw FxHedgingException::because('contract_has_settlements');
            }

            ContractAllocation::query()->where('contract_id', $contract->getKey())->where('status', AllocationStatus::Open->value)->update(['status' => AllocationStatus::Cancelled->value]);
            $contract->forceFill(['status' => ContractStatus::Cancelled->value, 'allocated_notional' => '0.00'])->save();

            return $contract;
        });
    }

    /**
     * @throws FxHedgingException contract_not_expirable
     */
    public function expire(string $id, ?CarbonImmutable $today = null): FxHedgingDerivativeContract
    {
        $today ??= CarbonImmutable::today();
        $contract = $this->contracts->find($id);

        if (! in_array($contract->status, [ContractStatus::Active, ContractStatus::PartiallyAllocated], true) || ! $contract->maturity_date->startOfDay()->lessThan($today)) {
            throw FxHedgingException::because('contract_not_expirable', ['status' => $contract->status->value]);
        }

        $contract->forceFill(['status' => ContractStatus::Expired->value])->save();

        return $contract;
    }

    /**
     * @return Collection<int, ContractAllocation>
     */
    public function allocations(string $contractId): Collection
    {
        return ContractAllocation::query()->where('contract_id', $this->contracts->find($contractId)->getKey())->orderBy('created_at')->get();
    }

    /**
     * @return Collection<int, Valuation>
     */
    public function valuations(string $contractId): Collection
    {
        return Valuation::query()->where('contract_id', $this->contracts->find($contractId)->getKey())->orderByDesc('valuation_date')->get();
    }

    /**
     * @return Collection<int, AccountingEntry>
     */
    public function entries(string $contractId): Collection
    {
        return AccountingEntry::query()->where('contract_id', $this->contracts->find($contractId)->getKey())->orderBy('entry_date')->orderBy('created_at')->get();
    }

    public function postEntry(string $contractId, string $entryId, ?string $actorId): AccountingEntry
    {
        $contract = $this->contracts->find($contractId);
        $entry = AccountingEntry::query()->where('contract_id', $contract->getKey())->find($entryId) ?? throw FxHedgingException::because('entry_not_found', [], 404);

        return DB::transaction(fn (): AccountingEntry => $this->poster->postEntry($entry, $actorId));
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalise(array $data): array
    {
        $instrument = InstrumentType::from((string) $data['instrument_type']);
        $buy = strtoupper((string) $data['buy_currency']);
        $sell = strtoupper((string) $data['sell_currency']);

        if ($buy === $sell) {
            throw FxHedgingException::because('currencies_must_differ');
        }

        $trade = CarbonImmutable::parse((string) $data['trade_date']);
        $value = CarbonImmutable::parse((string) $data['value_date']);
        $maturity = CarbonImmutable::parse((string) $data['maturity_date']);

        if ($value->lessThan($trade) || $maturity->lessThan($value)) {
            throw FxHedgingException::because('contract_dates_invalid');
        }

        $notional = Dec::norm((string) $data['notional_amount']);

        if (! Dec::isPositive($notional)) {
            throw FxHedgingException::because('notional_not_positive');
        }

        $spot = isset($data['spot_rate_at_inception']) && $data['spot_rate_at_inception'] !== '' ? Dec::norm((string) $data['spot_rate_at_inception']) : null;
        $points = isset($data['swap_points']) && $data['swap_points'] !== '' ? Dec::norm((string) $data['swap_points']) : '0';
        $cap = isset($data['option_cap_rate']) && $data['option_cap_rate'] !== '' ? Dec::norm((string) $data['option_cap_rate']) : null;
        $floor = isset($data['option_floor_rate']) && $data['option_floor_rate'] !== '' ? Dec::norm((string) $data['option_floor_rate']) : null;
        $strike = isset($data['forward_strike_rate']) && $data['forward_strike_rate'] !== '' ? Dec::norm((string) $data['forward_strike_rate']) : null;

        if ($instrument === InstrumentType::FxOptionCollar) {
            if ($cap === null || $floor === null || Dec::cmp($cap, $floor) < 0) {
                throw FxHedgingException::because('collar_bounds_invalid');
            }

            $strike ??= Dec::div(Dec::add($cap, $floor), '2');
        } else {
            $cap = null;
            $floor = null;

            if ($strike === null && $spot !== null) {
                $strike = Dec::add($spot, $points);
            }
        }

        if ($instrument === InstrumentType::FxSwap && $spot === null) {
            throw FxHedgingException::because('swap_needs_spot');
        }

        if ($strike === null || ! Dec::isPositive($strike)) {
            throw FxHedgingException::because('strike_required');
        }

        if (! empty($data['company_id']) && ! DB::table('companies')->where('tenant_id', $this->profile->tenantId())->whereNull('deleted_at')->where('id', (string) $data['company_id'])->exists()) {
            throw FxHedgingException::because('company_not_found', [], 404);
        }

        $attributes = [
            'company_id' => $data['company_id'] ?? null,
            'bank_counterparty_id' => $data['bank_counterparty_id'] ?? null,
            'bank_counterparty_name' => $data['bank_counterparty_name'] ?? null,
            'instrument_type' => $instrument->value,
            'hedge_purpose' => HedgePurpose::from((string) $data['hedge_purpose'])->value,
            'buy_currency' => $buy,
            'sell_currency' => $sell,
            'notional_amount' => Dec::money($notional),
            'forward_strike_rate' => Dec::round($strike, 8),
            'spot_rate_at_inception' => $spot === null ? null : Dec::round($spot, 8),
            'swap_points' => Dec::round($points, 8),
            'option_cap_rate' => $cap === null ? null : Dec::round($cap, 8),
            'option_floor_rate' => $floor === null ? null : Dec::round($floor, 8),
            'trade_date' => $trade->toDateString(),
            'value_date' => $value->toDateString(),
            'maturity_date' => $maturity->toDateString(),
            'hedged_item_description' => $data['hedged_item_description'] ?? null,
            'hedge_documentation' => $data['hedge_documentation'] ?? null,
        ];

        if (! empty($data['contract_code'])) {
            $attributes['contract_code'] = (string) $data['contract_code'];
        }

        return $attributes;
    }

    /**
     * @return array<string, mixed>
     */
    private function contractData(FxHedgingDerivativeContract $contract): array
    {
        return [
            'company_id' => $contract->company_id, 'bank_counterparty_id' => $contract->bank_counterparty_id, 'bank_counterparty_name' => $contract->bank_counterparty_name,
            'contract_code' => $contract->contract_code, 'instrument_type' => $contract->instrument_type->value, 'hedge_purpose' => $contract->hedge_purpose->value,
            'buy_currency' => $contract->buy_currency, 'sell_currency' => $contract->sell_currency, 'notional_amount' => $contract->notional_amount,
            'forward_strike_rate' => $contract->forward_strike_rate, 'spot_rate_at_inception' => $contract->spot_rate_at_inception, 'swap_points' => $contract->swap_points,
            'option_cap_rate' => $contract->option_cap_rate, 'option_floor_rate' => $contract->option_floor_rate, 'trade_date' => $contract->trade_date->toDateString(),
            'value_date' => $contract->value_date->toDateString(), 'maturity_date' => $contract->maturity_date->toDateString(),
            'hedged_item_description' => $contract->hedged_item_description, 'hedge_documentation' => $contract->hedge_documentation,
        ];
    }

    private function nextCode(): string
    {
        $year = CarbonImmutable::now()->format('Y');
        $next = FxHedgingDerivativeContract::query()->withTrashed()->count() + 1;

        do {
            $code = sprintf('FXH-%s-%04d', $year, $next++);
        } while ($this->contracts->codeExists($code));

        return $code;
    }
}
