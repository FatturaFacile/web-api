<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\FxHedgingTreasury\Domain\Enums\RateSource;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Models\MarketRate;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * FX spot and forward curve (ECB / SNB feeds and manual overrides). A rate is stored as base -> quote ("1 base = rate quote"); the tenant rows win over
 * the global baseline and a manual override wins over a feed row of the same day. Spots are found directly, inverted, or crossed through EUR / CHF / USD.
 * The forward of a maturity is interpolated on the stored points (observable); without them it follows from the interest rate parity of the money
 * market rates in config (not observable: the valuation is then reported at level 3 of the fair value hierarchy).
 */
final class MarketRateService
{
    private const array PIVOTS = ['EUR', 'CHF', 'USD'];

    public function __construct(private readonly TenantProfile $profile) {}

    public function spot(string $base, string $quote, CarbonImmutable $date): ?string
    {
        $base = strtoupper($base);
        $quote = strtoupper($quote);

        if ($base === $quote) {
            return '1';
        }

        $direct = $this->directSpot($base, $quote, $date);

        if ($direct !== null) {
            return $direct;
        }

        foreach (self::PIVOTS as $pivot) {
            if ($pivot === $base || $pivot === $quote) {
                continue;
            }

            $first = $this->directSpot($base, $pivot, $date);
            $second = $this->directSpot($pivot, $quote, $date);

            if ($first !== null && $second !== null) {
                return Dec::round(Dec::mul($first, $second), 8);
            }
        }

        return null;
    }

    /**
     * @throws FxHedgingException rate_unavailable
     */
    public function requireSpot(string $base, string $quote, CarbonImmutable $date): string
    {
        return $this->spot($base, $quote, $date) ?? throw FxHedgingException::because('rate_unavailable', ['pair' => strtoupper($base).'/'.strtoupper($quote), 'date' => $date->toDateString()]);
    }

    /** Rate that converts one unit of the currency into the reporting currency. */
    public function toReporting(string $currency, CarbonImmutable $date): string
    {
        return $this->requireSpot($currency, $this->profile->reportingCurrency(), $date);
    }

    /**
     * @return array{spot: string, forward: string, observable: bool}
     *
     * @throws FxHedgingException rate_unavailable
     */
    public function forward(string $base, string $quote, CarbonImmutable $date, CarbonImmutable $maturity): array
    {
        $spot = $this->requireSpot($base, $quote, $date);
        $days = max(0, (int) $date->startOfDay()->diffInDays($maturity->startOfDay(), false));

        if ($days === 0) {
            return ['spot' => $spot, 'forward' => Dec::round($spot, 8), 'observable' => true];
        }

        $points = $this->curve(strtoupper($base), strtoupper($quote), $date);
        $points[0] = $spot;
        ksort($points);
        $tenors = array_keys($points);
        $last = (int) end($tenors);

        if (count($points) >= 2 && $days <= $last) {
            $lower = 0;
            $upper = $last;

            foreach ($tenors as $tenor) {
                if ($tenor <= $days) {
                    $lower = $tenor;
                }

                if ($tenor >= $days) {
                    $upper = $tenor;

                    break;
                }
            }

            if ($upper === $lower) {
                return ['spot' => $spot, 'forward' => Dec::round($points[$lower], 8), 'observable' => true];
            }

            $weight = Dec::div((string) ($days - $lower), (string) ($upper - $lower));
            $forward = Dec::add($points[$lower], Dec::mul(Dec::sub($points[$upper], $points[$lower]), $weight));

            return ['spot' => $spot, 'forward' => Dec::round($forward, 8), 'observable' => true];
        }

        return ['spot' => $spot, 'forward' => $this->parityForward($spot, strtoupper($base), strtoupper($quote), $days), 'observable' => false];
    }

    /** Covered interest parity: F = S x (1 + r_quote x T) / (1 + r_base x T), simple interest on ACT/365. */
    public function parityForward(string $spot, string $base, string $quote, int $days): string
    {
        $time = Dec::div((string) $days, '365');
        $quoteGrowth = Dec::add('1', Dec::mul(Dec::div($this->rate($quote), '100'), $time));
        $baseGrowth = Dec::add('1', Dec::mul(Dec::div($this->rate($base), '100'), $time));

        return Dec::round(Dec::div(Dec::mul($spot, $quoteGrowth), $baseGrowth), 8);
    }

    /** Money market rate (percent p.a.) of a currency: the discount rate of the valuation. */
    public function rate(string $currency): string
    {
        return (string) config('fx_hedging.interest_rates.'.strtoupper($currency), '0');
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MarketRate>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = MarketRate::query()->orderByDesc('rate_date')->orderBy('base_currency')->orderBy('quote_currency')->orderBy('tenor_days');

        foreach (['base_currency', 'quote_currency'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, strtoupper((string) $filters[$field]));
            }
        }

        if (! empty($filters['source'])) {
            $query->where('source', strtolower((string) $filters['source']));
        }

        if (! empty($filters['date'])) {
            $query->whereDate('rate_date', '<=', (string) $filters['date']);
        }

        if (isset($filters['tenor_days'])) {
            $query->where('tenor_days', (int) $filters['tenor_days']);
        }

        return $query->paginate($perPage);
    }

    /**
     * Stores (or replaces) a rate of the company, e.g. a manual override.
     *
     * @param  array{rate_date: string, base_currency: string, quote_currency: string, rate: string|int|float, tenor_days?: int|null, swap_points?: string|int|float|null, source?: string|null}  $data
     */
    public function store(array $data, ?string $actorId, bool $manual = true): MarketRate
    {
        $base = strtoupper($data['base_currency']);
        $quote = strtoupper($data['quote_currency']);
        $tenor = (int) ($data['tenor_days'] ?? 0);
        $date = CarbonImmutable::parse($data['rate_date']);
        $source = $manual ? RateSource::Manual : (RateSource::tryFrom((string) ($data['source'] ?? '')) ?? RateSource::Manual);

        if ($base === $quote) {
            throw FxHedgingException::because('rate_same_currency');
        }

        $rate = Dec::norm((string) $data['rate']);

        if (! Dec::isPositive($rate)) {
            throw FxHedgingException::because('rate_not_positive');
        }

        $points = isset($data['swap_points']) ? Dec::norm((string) $data['swap_points']) : '0';

        if ($tenor > 0 && ! isset($data['swap_points'])) {
            $spot = $this->spot($base, $quote, $date);
            $points = $spot === null ? '0' : Dec::sub($rate, $spot);
        }

        $attributes = [
            'rate' => Dec::round($rate, 8),
            'swap_points' => Dec::round($points, 8),
            'is_manual' => $source === RateSource::Manual,
        ];

        $key = ['tenant_id' => $this->profile->tenantId(), 'rate_date' => $date->toDateString(), 'base_currency' => $base, 'quote_currency' => $quote, 'tenor_days' => $tenor, 'source' => $source->value];
        $existing = MarketRate::query()->withoutGlobalScopes()
            ->where(array_diff_key($key, ['rate_date' => true]))->whereDate('rate_date', $date->toDateString())->whereNull('deleted_at')->first();

        if ($existing !== null) {
            $existing->forceFill($attributes)->save();

            return $existing;
        }

        return MarketRate::query()->create($key + $attributes + ['created_by' => $actorId]);
    }

    /**
     * Imports the daily fixing of a central bank: ECB quotes foreign currencies per 1 EUR, SNB quotes CHF per 1 unit of the foreign currency.
     *
     * @param  array<string, string|int|float>  $quotes  currency => rate
     * @return list<MarketRate>
     */
    public function importFixing(RateSource $source, string $date, array $quotes, ?string $actorId): array
    {
        if (! in_array($source, [RateSource::Ecb, RateSource::Snb], true)) {
            throw FxHedgingException::because('rate_source_not_importable');
        }

        $stored = [];

        foreach ($quotes as $currency => $value) {
            $currency = strtoupper((string) $currency);
            [$base, $quote] = $source === RateSource::Ecb ? ['EUR', $currency] : [$currency, 'CHF'];

            if ($base === $quote) {
                continue;
            }

            $row = $this->store(['rate_date' => $date, 'base_currency' => $base, 'quote_currency' => $quote, 'rate' => $value, 'tenor_days' => 0, 'source' => $source->value], $actorId, false);
            $stored[] = $row;
        }

        return $stored;
    }

    /**
     * @throws FxHedgingException rate_not_found
     */
    public function delete(string $id): void
    {
        $row = MarketRate::query()->where('tenant_id', $this->profile->tenantId())->find($id) ?? throw FxHedgingException::because('rate_not_found', [], 404);
        $row->delete();
    }

    private function directSpot(string $base, string $quote, CarbonImmutable $date): ?string
    {
        $row = $this->latest($base, $quote, 0, $date);

        if ($row !== null) {
            return Dec::round((string) $row->rate, 8);
        }

        $inverse = $this->latest($quote, $base, 0, $date);

        if ($inverse !== null && Dec::isPositive((string) $inverse->rate)) {
            return Dec::round(Dec::div('1', (string) $inverse->rate), 8);
        }

        return null;
    }

    private function latest(string $base, string $quote, int $tenor, CarbonImmutable $date): ?MarketRate
    {
        return MarketRate::query()
            ->where('base_currency', $base)
            ->where('quote_currency', $quote)
            ->where('tenor_days', $tenor)
            ->whereDate('rate_date', '<=', $date->toDateString())
            ->orderByDesc('rate_date')
            ->orderByDesc('is_manual')
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
            ->first();
    }

    /**
     * Outright forward rates per tenor (days) of the latest day that has forward points for the pair, direct or inverted.
     *
     * @return array<int, string>
     */
    private function curve(string $base, string $quote, CarbonImmutable $date): array
    {
        foreach ([[$base, $quote, false], [$quote, $base, true]] as [$b, $q, $invert]) {
            $latestDate = MarketRate::query()->where('base_currency', $b)->where('quote_currency', $q)->where('tenor_days', '>', 0)
                ->whereDate('rate_date', '<=', $date->toDateString())->max('rate_date');

            if ($latestDate === null) {
                continue;
            }

            $rows = MarketRate::query()->where('base_currency', $b)->where('quote_currency', $q)->where('tenor_days', '>', 0)
                ->whereDate('rate_date', substr((string) $latestDate, 0, 10))
                ->orderByDesc('is_manual')->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')->get();

            $points = [];

            foreach ($rows as $row) {
                $tenor = (int) $row->tenor_days;

                if (isset($points[$tenor])) {
                    continue;
                }

                $points[$tenor] = $invert ? Dec::div('1', (string) $row->rate) : (string) $row->rate;
            }

            return $points;
        }

        return [];
    }
}
