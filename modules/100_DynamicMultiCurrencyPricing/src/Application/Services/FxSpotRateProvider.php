<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\ExchangeRate;
use Carbon\Carbon;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\FxSource;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\SpotRate;

/**
 * Daily spot rates of the platform exchange-rate table (ECB, SNB, ESTV monthly average and the manual rates of the company), read for the
 * pricing: the stored pair, its inverse or a cross through EUR or CHF. It never answers with a built-in rate: a pair without a recent rate
 * is unavailable (null), so a price or a margin is never computed on a made-up conversion.
 */
final class FxSpotRateProvider
{
    /** Source of the rate-table row for a price list FX source. */
    private const array SOURCE_CODES = [
        'SNB_BNS' => 'snb',
        'ECB_BCE' => 'ecb',
        'ESTV_AFC' => 'estv',
        'MANUAL' => 'manual',
    ];

    /** Pivot currencies tried for a cross rate. */
    private const array PIVOTS = ['EUR', 'CHF'];

    /**
     * Rate of a pair from one source, or the first source of the order that has one.
     *
     * @param  list<FxSource>|null  $sources  publishers by preference; null means the official daily sources (SNB, ECB) and then the manual rates
     */
    public function spot(string $from, string $to, ?array $sources = null, ?CarbonInterface $on = null): ?SpotRate
    {
        $from = strtoupper($from);
        $to = strtoupper($to);
        $on = CarbonImmutable::instance($on ?? now())->startOfDay();

        if ($from === $to) {
            return new SpotRate($from, $to, '1.000000', $on->toDateString(), 'identity', 'identity');
        }

        foreach ($sources ?? [FxSource::SNB_BNS, FxSource::ECB_BCE, FxSource::MANUAL] as $source) {
            $code = self::SOURCE_CODES[$source->value];
            $rate = $this->pair($from, $to, $code, $on) ?? $this->cross($from, $to, $code, $on);

            if ($rate !== null) {
                return $rate;
            }
        }

        return null;
    }

    /**
     * Rate of a pair only if it is not older than `$maxAgeDays` days; null otherwise (stale rates do not price anything).
     *
     * @param  list<FxSource>|null  $sources
     */
    public function freshSpot(string $from, string $to, ?array $sources = null, ?CarbonInterface $on = null, ?int $maxAgeDays = null): ?SpotRate
    {
        $rate = $this->spot($from, $to, $sources, $on);

        if ($rate === null || $rate->source === 'identity') {
            return $rate;
        }

        $maxAge = $maxAgeDays ?? (int) config('fx_pricing.max_rate_age_days', 5);
        $age = (int) CarbonImmutable::parse($rate->effectiveDate)->startOfDay()->diffInDays(CarbonImmutable::instance($on ?? now())->startOfDay(), false);

        return $age <= $maxAge ? $rate : null;
    }

    private function pair(string $from, string $to, string $sourceCode, CarbonImmutable $on, string $path = 'direct'): ?SpotRate
    {
        $direct = $this->latest($from, $to, $sourceCode, $on);

        if ($direct !== null && Decimal::isPositive((string) $direct->rate)) {
            return new SpotRate($from, $to, Decimal::of((string) $direct->rate, 6), Carbon::parse((string) $direct->effective_date)->toDateString(), $sourceCode, $path);
        }

        $inverse = $this->latest($to, $from, $sourceCode, $on);

        if ($inverse !== null && Decimal::isPositive((string) $inverse->rate)) {
            // The inverse is rounded half up, not cut: 1 / 0.95 is 1.052632 and a truncated 1.052631 would bias every converted amount.
            return new SpotRate($from, $to, Decimal::round(Decimal::div('1', (string) $inverse->rate, 12), 6), Carbon::parse((string) $inverse->effective_date)->toDateString(), $sourceCode, 'inverse');
        }

        return null;
    }

    private function cross(string $from, string $to, string $sourceCode, CarbonImmutable $on): ?SpotRate
    {
        foreach (self::PIVOTS as $pivot) {
            if ($pivot === $from || $pivot === $to) {
                continue;
            }

            $first = $this->pair($from, $pivot, $sourceCode, $on);
            $second = $first === null ? null : $this->pair($pivot, $to, $sourceCode, $on);

            if ($first !== null && $second !== null) {
                return new SpotRate(
                    $from,
                    $to,
                    Decimal::mul($first->rate, $second->rate, 6),
                    min($first->effectiveDate, $second->effectiveDate),
                    $sourceCode,
                    'cross:'.$pivot,
                );
            }
        }

        return null;
    }

    private function latest(string $source, string $target, string $sourceCode, CarbonImmutable $on): ?ExchangeRate
    {
        return ExchangeRate::query()
            ->where('source', $source)
            ->where('target', $target)
            ->where('rate_source', $sourceCode)
            ->whereNull('superseded_by')
            ->where('effective_date', '<=', $on->toDateString())
            ->orderByDesc('effective_date')
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
            ->orderByDesc('version')
            ->first();
    }
}
