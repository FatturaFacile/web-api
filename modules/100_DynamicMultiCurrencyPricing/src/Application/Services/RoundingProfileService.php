<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\CommercialRoundingEngine;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingResult;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingSpec;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;

/**
 * Rounding profiles of the company (and the shipped ones, which are read-only) and the live preview that tests an amount against a profile.
 */
final class RoundingProfileService
{
    public function __construct(private readonly CommercialRoundingEngine $engine) {}

    /**
     * @param  array<string, mixed>  $filters  `currency`, `strategy`, `active`, `search`
     * @return LengthAwarePaginator<int, RoundingProfile>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return RoundingProfile::query()
            ->when(! empty($filters['currency']), static fn ($query) => $query->whereIn('currency_code', [strtoupper((string) $filters['currency']), '*']))
            ->when(! empty($filters['strategy']), static fn ($query) => $query->where('strategy', (string) $filters['strategy']))
            ->when(isset($filters['active']) && $filters['active'] !== '', static fn ($query) => $query->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(! empty($filters['search']), static function ($query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(COALESCE(name, \'\')) LIKE ?', [$term]));
            })
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
            ->orderBy('code')
            ->paginate($perPage);
    }

    public function find(string $id): RoundingProfile
    {
        return RoundingProfile::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): RoundingProfile
    {
        $payload = $this->payload($data);

        return DB::transaction(function () use ($payload, $userId): RoundingProfile {
            $profile = RoundingProfile::query()->create($payload + ['created_by' => $userId]);
            $this->enforceSingleDefault($profile);

            return $profile->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): RoundingProfile
    {
        $profile = $this->editable($id);
        $payload = $this->payload($data);

        return DB::transaction(function () use ($profile, $payload): RoundingProfile {
            $profile->update($payload);
            $this->enforceSingleDefault($profile);

            return $profile->refresh();
        });
    }

    public function delete(string $id): void
    {
        $profile = $this->editable($id);

        if (CurrencyPriceList::query()->where('rounding_profile_id', $profile->id)->exists()) {
            throw FxPricingException::because('rounding_profile_in_use');
        }

        $profile->delete();
    }

    /**
     * The rules a price list rounds with: its own profile, else the default profile of its currency, else the cent.
     */
    public function specFor(CurrencyPriceList $list): RoundingSpec
    {
        $profile = $list->roundingProfile ?? RoundingProfile::query()
            ->where('is_active', true)
            ->where('is_default', true)
            ->whereIn('currency_code', [$list->target_currency->value, '*'])
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
            ->orderByRaw("CASE WHEN currency_code = '*' THEN 1 ELSE 0 END")
            ->first();

        return $profile?->spec() ?? new RoundingSpec(RoundingStrategy::HALF_UP_2_DECIMALS);
    }

    /**
     * Live rounding test: an amount against a stored profile, or against the rules typed in the form.
     *
     * @param  array<string, mixed>  $data  `amount` and either `rounding_profile_id` or the rules (`strategy`, `direction`, `step_value`, `decimal_places`, `price_tiers`)
     */
    public function preview(array $data): RoundingResult
    {
        $spec = ! empty($data['rounding_profile_id'])
            ? $this->find((string) $data['rounding_profile_id'])->spec()
            : $this->specOf($data);

        return $this->engine->explain((string) $data['amount'], $spec);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function specOf(array $data): RoundingSpec
    {
        $payload = $this->payload($data + ['code' => 'PREVIEW']);

        return new RoundingSpec(
            RoundingStrategy::from($payload['strategy']),
            RoundingDirection::from($payload['direction']),
            $payload['step_value'],
            (int) $payload['decimal_places'],
            $payload['price_tiers'] ?? [],
        );
    }

    private function editable(string $id): RoundingProfile
    {
        $profile = $this->find($id);

        if ($profile->isGlobal()) {
            throw FxPricingException::because('rounding_profile_read_only', [], 403);
        }

        return $profile;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function payload(array $data): array
    {
        $strategy = RoundingStrategy::from((string) $data['strategy']);
        $step = isset($data['step_value']) && $data['step_value'] !== '' ? Decimal::of((string) $data['step_value'], 4) : null;

        if ($strategy === RoundingStrategy::CUSTOM_STEP && ($step === null || ! Decimal::isPositive($step))) {
            throw FxPricingException::because('rounding_step_required');
        }

        $tiers = $this->tiers($data['price_tiers'] ?? null);

        return [
            'code' => strtoupper(trim((string) $data['code'])),
            'name' => isset($data['name']) ? trim((string) $data['name']) : null,
            'name_key' => $data['name_key'] ?? null,
            'currency_code' => strtoupper((string) ($data['currency_code'] ?? '*')),
            'strategy' => $strategy->value,
            'direction' => (RoundingDirection::tryFrom((string) ($data['direction'] ?? '')) ?? RoundingDirection::NEAREST)->value,
            'step_value' => $step,
            'decimal_places' => (int) ($data['decimal_places'] ?? 2),
            'price_tiers' => $tiers === [] ? null : $tiers,
            'is_default' => (bool) ($data['is_default'] ?? false),
            'is_active' => (bool) ($data['is_active'] ?? true),
        ];
    }

    /**
     * Tier rules sorted by their lower bound, each one valid and without overlap.
     *
     * @return list<array<string, mixed>>
     */
    private function tiers(mixed $tiers): array
    {
        if (! is_array($tiers) || $tiers === []) {
            return [];
        }

        $clean = [];

        foreach ($tiers as $tier) {
            $strategy = RoundingStrategy::tryFrom((string) ($tier['strategy'] ?? ''));

            if ($strategy === null) {
                throw FxPricingException::because('rounding_tier_invalid', ['strategy' => (string) ($tier['strategy'] ?? '')]);
            }

            $from = isset($tier['from']) && $tier['from'] !== '' ? Decimal::of((string) $tier['from'], 4) : null;
            $to = isset($tier['to']) && $tier['to'] !== '' ? Decimal::of((string) $tier['to'], 4) : null;

            if ($from !== null && $to !== null && Decimal::cmp($from, $to, 4) >= 0) {
                throw FxPricingException::because('rounding_tier_range', ['from' => $from, 'to' => $to]);
            }

            $clean[] = [
                'from' => $from,
                'to' => $to,
                'strategy' => $strategy->value,
                'step_value' => isset($tier['step_value']) && $tier['step_value'] !== '' ? Decimal::of((string) $tier['step_value'], 4) : null,
                'decimal_places' => isset($tier['decimal_places']) ? (int) $tier['decimal_places'] : null,
                'direction' => RoundingDirection::tryFrom((string) ($tier['direction'] ?? ''))?->value,
            ];
        }

        usort($clean, static fn (array $a, array $b): int => Decimal::cmp((string) ($a['from'] ?? '0'), (string) ($b['from'] ?? '0'), 4));

        foreach ($clean as $index => $tier) {
            $next = $clean[$index + 1] ?? null;

            if ($next !== null && ($tier['to'] === null || Decimal::cmp((string) $tier['to'], (string) ($next['from'] ?? '0'), 4) > 0)) {
                throw FxPricingException::because('rounding_tier_overlap');
            }
        }

        return $clean;
    }

    /** Only one default profile per company and currency. */
    private function enforceSingleDefault(RoundingProfile $profile): void
    {
        if (! $profile->is_default) {
            return;
        }

        RoundingProfile::query()
            ->where('currency_code', $profile->currency_code)
            ->where('tenant_id', $profile->tenant_id)
            ->where('id', '!=', $profile->id)
            ->where('is_default', true)
            ->update(['is_default' => false]);
    }
}
