<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Models\ExchangeRate;

/**
 * ECB euro reference rates (units of the currency per euro). A day without a published rate (weekend, holiday) takes the latest earlier rate within
 * a week. The rates come from the import endpoint; the engine never calls an external service.
 */
final class ExchangeRateService
{
    /** Days a rate stays valid after its publication. */
    private const int MAX_AGE_DAYS = 7;

    private const int MICRO = 1_000_000;

    /**
     * Rate of the currency in millionths (units per euro x 1,000,000).
     */
    public function rateMicro(string $currency, CarbonImmutable $date): int
    {
        $currency = strtoupper($currency);

        if ($currency === 'EUR') {
            return self::MICRO;
        }

        $row = ExchangeRate::query()
            ->where('currency', $currency)
            ->whereDate('rate_date', '<=', $date->toDateString())
            ->whereDate('rate_date', '>=', $date->subDays(self::MAX_AGE_DAYS)->toDateString())
            ->orderByDesc('rate_date')
            ->first();

        if ($row === null) {
            throw TaxEngineException::because('exchange_rate_missing', ['currency' => $currency, 'date' => $date->toDateString()]);
        }

        return (int) round((float) $row->rate_per_eur * self::MICRO);
    }

    /**
     * Amount in the currency converted to euro (minor units).
     */
    public function toEurMinor(int $minor, string $currency, CarbonImmutable $date): int
    {
        return Money::divideHalfUp($minor * self::MICRO, $this->rateMicro($currency, $date));
    }

    /**
     * Amount in the currency converted to Swiss francs (minor units), through the euro reference rates.
     */
    public function toChfMinor(int $minor, string $currency, CarbonImmutable $date): int
    {
        if (strtoupper($currency) === 'CHF') {
            return $minor;
        }

        return Money::divideHalfUp($this->toEurMinor($minor, $currency, $date) * $this->rateMicro('CHF', $date), self::MICRO);
    }
}
