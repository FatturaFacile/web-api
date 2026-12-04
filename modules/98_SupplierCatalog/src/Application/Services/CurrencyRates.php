<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Facades\DB;

/**
 * Exchange rates for the comparison of offers in different currencies: the latest rate of the exchange_rates table on or before the date,
 * direct, inverted or through the euro. A currency pair without any rate has no result (null) and the offer is left out of the comparison.
 */
final class CurrencyRates
{
    /**
     * @var array<string, float|null>
     */
    private array $cache = [];

    public function baseCurrency(string $tenantId): string
    {
        $currency = DB::table('tenants')->where('id', $tenantId)->value('default_currency');

        return is_string($currency) && strlen($currency) === 3 ? strtoupper($currency) : 'EUR';
    }

    public function rate(string $from, string $to, ?string $date = null): ?float
    {
        $from = strtoupper($from);
        $to = strtoupper($to);

        if ($from === $to) {
            return 1.0;
        }

        $date ??= now()->toDateString();
        $key = $from.'>'.$to.'@'.$date;

        if (! array_key_exists($key, $this->cache)) {
            $this->cache[$key] = $this->direct($from, $to, $date) ?? $this->throughEuro($from, $to, $date);
        }

        return $this->cache[$key];
    }

    private function direct(string $from, string $to, string $date): ?float
    {
        $rate = DB::table('exchange_rates')->where('source', $from)->where('target', $to)->where('effective_date', '<=', $date)->orderByDesc('effective_date')->value('rate');

        if ($rate !== null && (float) $rate > 0) {
            return (float) $rate;
        }

        $inverse = DB::table('exchange_rates')->where('source', $to)->where('target', $from)->where('effective_date', '<=', $date)->orderByDesc('effective_date')->value('rate');

        return $inverse !== null && (float) $inverse > 0 ? 1 / (float) $inverse : null;
    }

    private function throughEuro(string $from, string $to, string $date): ?float
    {
        if ($from === 'EUR' || $to === 'EUR') {
            return null;
        }

        $first = $this->direct($from, 'EUR', $date);
        $second = $this->direct('EUR', $to, $date);

        return $first !== null && $second !== null ? $first * $second : null;
    }
}
