<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Application\Services\ExchangeRateService;
use Modules\MultiBranch\Application\Contracts\PriceCurrencyConverter;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Throwable;

/** Currency conversion through the euro reference rates imported by the international tax engine (units per euro). */
final class TaxEnginePriceCurrencyConverter implements PriceCurrencyConverter
{
    public function __construct(private readonly ExchangeRateService $rates) {}

    public function convert(float $amount, string $from, string $to, string $date): float
    {
        $from = strtoupper($from);
        $to = strtoupper($to);

        if ($from === $to) {
            return $amount;
        }

        try {
            $day = CarbonImmutable::parse($date);
            $perEurFrom = $this->rates->rateMicro($from, $day);
            $perEurTo = $this->rates->rateMicro($to, $day);
        } catch (Throwable) {
            throw MultiBranchRuleViolation::because('exchange_rate_missing', ['from' => $from, 'to' => $to, 'date' => $date], 422);
        }

        return round($amount * $perEurTo / $perEurFrom, 4);
    }
}
