<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\CorridorStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\ProposalStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorRule;

/**
 * Currency price lists of the company: pegged to a base price list or to the cost, with an FX rate, a markup, a rounding profile, a minimum margin
 * and the FX adjustment clause of the quote PDF. A new list gets its FX corridor with the tolerance of the configuration, so it is monitored from
 * the first day.
 */
final class CurrencyPriceListService
{
    public function __construct(private readonly PriceListPublisher $publisher) {}

    /**
     * @param  array<string, mixed>  $filters  `currency`, `peg_source`, `corridor_status`, `active`, `search`
     * @return LengthAwarePaginator<int, CurrencyPriceList>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return CurrencyPriceList::query()
            ->with(['roundingProfile', 'corridorRule', 'basePriceList', 'proposals' => static fn ($query) => $query->where('status', ProposalStatus::PENDING->value)])
            ->withCount('items')
            ->when(! empty($filters['currency']), static fn ($query) => $query->where('target_currency', strtoupper((string) $filters['currency'])))
            ->when(! empty($filters['peg_source']), static fn ($query) => $query->where('peg_source_type', (string) $filters['peg_source']))
            ->when(isset($filters['active']) && $filters['active'] !== '', static fn ($query) => $query->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(! empty($filters['search']), static function ($query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(COALESCE(name, \'\')) LIKE ?', [$term]));
            })
            ->when(! empty($filters['corridor_status']), fn ($query) => $this->whereCorridorStatus($query, (string) $filters['corridor_status']))
            ->orderBy('code')
            ->paginate($perPage);
    }

    public function find(string $id): CurrencyPriceList
    {
        return CurrencyPriceList::query()
            ->with(['roundingProfile', 'corridorRule', 'basePriceList', 'proposals' => static fn ($query) => $query->where('status', ProposalStatus::PENDING->value)])
            ->withCount('items')
            ->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CurrencyPriceList
    {
        $payload = $this->payload($data);
        $this->assertCodeFree((string) $payload['code'], null);

        return DB::transaction(function () use ($payload, $userId): CurrencyPriceList {
            $list = CurrencyPriceList::query()->create($payload + ['created_by' => $userId]);

            FxCorridorRule::query()->create([
                'currency_price_list_id' => $list->id,
                'reference_fx_rate' => $list->pegged_fx_rate,
                'lower_tolerance_pct' => Decimal::of((string) config('fx_pricing.default_corridor_tolerance_pct', '2.5'), 4),
                'upper_tolerance_pct' => Decimal::of((string) config('fx_pricing.default_corridor_tolerance_pct', '2.5'), 4),
                'consecutive_breach_days_threshold' => (int) config('fx_pricing.default_breach_days_threshold', 3),
                'auto_propose_recalculation' => true,
                'is_active' => true,
            ]);

            // The standard price list quotes and orders price from exists from the first day.
            $this->publisher->sync($list);

            return $this->find((string) $list->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CurrencyPriceList
    {
        $list = $this->find($id);
        $payload = $this->payload($data);
        $this->assertCodeFree((string) $payload['code'], (string) $list->id);

        $list->update($payload);
        $this->publisher->sync($list);

        return $this->find($id);
    }

    public function delete(string $id): void
    {
        $list = $this->find($id);

        DB::transaction(function () use ($list): void {
            $this->publisher->unpublish($list);
            $list->items()->delete();
            $list->corridorRule?->delete();
            $list->proposals()->delete();
            $list->delete();
        });
    }

    /**
     * Replace the FX corridor of a list. A new reference rate or tolerance starts a fresh breach streak.
     *
     * @param  array<string, mixed>  $data
     */
    public function saveCorridor(string $listId, array $data): FxCorridorRule
    {
        $list = $this->find($listId);
        $values = [
            'reference_fx_rate' => Decimal::of((string) $data['reference_fx_rate'], 6),
            'lower_tolerance_pct' => Decimal::of((string) $data['lower_tolerance_pct'], 4),
            'upper_tolerance_pct' => Decimal::of((string) $data['upper_tolerance_pct'], 4),
            'consecutive_breach_days_threshold' => (int) $data['consecutive_breach_days_threshold'],
            'auto_propose_recalculation' => (bool) ($data['auto_propose_recalculation'] ?? true),
            'is_active' => (bool) ($data['is_active'] ?? true),
        ];

        $rule = $list->corridorRule;

        if ($rule === null) {
            return FxCorridorRule::query()->create($values + ['currency_price_list_id' => $list->id]);
        }

        $changed = Decimal::cmp($values['reference_fx_rate'], (string) $rule->reference_fx_rate, 6) !== 0
            || Decimal::cmp($values['lower_tolerance_pct'], (string) $rule->lower_tolerance_pct, 4) !== 0
            || Decimal::cmp($values['upper_tolerance_pct'], (string) $rule->upper_tolerance_pct, 4) !== 0;

        $rule->update($values + ($changed ? ['current_breach_streak_days' => 0, 'last_breach_direction' => null, 'last_evaluated_rate_date' => null] : []));

        return $rule->refresh();
    }

    /**
     * Position of the list against its corridor: inside, on its way out (some days outside) or with a repricing proposal waiting.
     * Null for a list without an active corridor. The list is expected with its rule and pending proposals loaded.
     */
    public function corridorStatus(CurrencyPriceList $list): ?CorridorStatus
    {
        $rule = $list->corridorRule;

        if ($rule === null || ! $rule->is_active) {
            return null;
        }

        if ($list->proposals->contains(static fn ($proposal): bool => $proposal->status === ProposalStatus::PENDING)) {
            return CorridorStatus::BREACH_PROPOSAL_READY;
        }

        return $rule->current_breach_streak_days > 0 ? CorridorStatus::WARNING : CorridorStatus::IN_CORRIDOR;
    }

    /**
     * @param  Builder<CurrencyPriceList>  $query
     */
    private function whereCorridorStatus($query, string $status): void
    {
        $pending = static fn ($proposals) => $proposals->where('status', ProposalStatus::PENDING->value);

        match (CorridorStatus::tryFrom($status)) {
            CorridorStatus::BREACH_PROPOSAL_READY => $query->whereHas('proposals', $pending),
            CorridorStatus::WARNING => $query->whereDoesntHave('proposals', $pending)->whereHas('corridorRule', static fn ($rule) => $rule->where('is_active', true)->where('current_breach_streak_days', '>', 0)),
            CorridorStatus::IN_CORRIDOR => $query->whereDoesntHave('proposals', $pending)->whereHas('corridorRule', static fn ($rule) => $rule->where('is_active', true)->where('current_breach_streak_days', 0)),
            default => null,
        };
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function payload(array $data): array
    {
        $base = strtoupper((string) $data['base_currency']);
        $target = strtoupper((string) $data['target_currency']);
        $peg = PegSourceType::from((string) $data['peg_source_type']);
        $rate = Decimal::of((string) $data['pegged_fx_rate'], 6);

        if ($base === $target) {
            throw FxPricingException::because('same_currency');
        }

        if (! Decimal::isPositive($rate)) {
            throw FxPricingException::because('fx_rate_invalid');
        }

        if ($peg === PegSourceType::BASE_PRICE_LIST && empty($data['base_price_list_id'])) {
            throw FxPricingException::because('base_price_list_required');
        }

        $validFrom = $data['valid_from'] ?? null;
        $validTo = $data['valid_to'] ?? null;

        if ($validFrom !== null && $validTo !== null && $validTo < $validFrom) {
            throw FxPricingException::because('validity_range_invalid');
        }

        $clause = array_key_exists('fx_clause_enabled', $data) ? (bool) $data['fx_clause_enabled'] : $target !== $this->companyCurrency();
        $threshold = isset($data['fx_clause_threshold_pct']) && $data['fx_clause_threshold_pct'] !== ''
            ? Decimal::of((string) $data['fx_clause_threshold_pct'], 4)
            : Decimal::of((string) config('fx_pricing.default_corridor_tolerance_pct', '2.5'), 4);

        return [
            'code' => strtoupper(trim((string) $data['code'])),
            'name' => isset($data['name']) ? trim((string) $data['name']) : null,
            'name_key' => $data['name_key'] ?? null,
            'base_price_list_id' => $peg === PegSourceType::BASE_PRICE_LIST ? ($data['base_price_list_id'] ?? null) : null,
            'peg_source_type' => $peg->value,
            'base_currency' => $base,
            'target_currency' => $target,
            'pegged_fx_rate' => $rate,
            'fx_source' => (string) $data['fx_source'],
            'markup_percentage' => Decimal::of((string) ($data['markup_percentage'] ?? '0'), 4),
            'rounding_profile_id' => $data['rounding_profile_id'] ?? null,
            'min_margin_percentage' => isset($data['min_margin_percentage']) && $data['min_margin_percentage'] !== '' ? Decimal::of((string) $data['min_margin_percentage'], 4) : null,
            'fx_clause_enabled' => $clause,
            'fx_clause_threshold_pct' => $clause ? $threshold : ($data['fx_clause_threshold_pct'] ?? null),
            'fx_clause_template_key' => $data['fx_clause_template_key'] ?? ($clause ? 'PDF.QUOTE.FX_CLAUSE.STANDARD' : null),
            'valid_from' => $validFrom,
            'valid_to' => $validTo,
            'is_active' => (bool) ($data['is_active'] ?? true),
        ];
    }

    private function assertCodeFree(string $code, ?string $ignoreId): void
    {
        $taken = CurrencyPriceList::query()
            ->where('code', $code)
            ->when($ignoreId !== null, static fn ($query) => $query->where('id', '!=', $ignoreId))
            ->exists();

        if ($taken) {
            throw FxPricingException::because('code_taken', ['code' => $code]);
        }
    }

    private function companyCurrency(): string
    {
        $tenantId = app(TenantContext::class)->getTenantId();
        $currency = $tenantId === null ? null : Tenant::query()->whereKey($tenantId)->value('default_currency');

        return strtoupper((string) ($currency ?: 'EUR'));
    }
}
