<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\TariffScheme;

/**
 * The tariffs valid on one date, by scheme and tariff code.
 */
final readonly class TariffBook
{
    /** @var array<string, TariffRate> */
    private array $rates;

    /**
     * @param  list<TariffRate>  $rates  the tariffs valid on the date, the company overrides after the global ones
     */
    public function __construct(array $rates)
    {
        $indexed = [];

        foreach ($rates as $rate) {
            $indexed[$rate->scheme->value.'|'.$rate->code] = $rate;
        }

        $this->rates = $indexed;
    }

    public function find(TariffScheme $scheme, string $code): ?TariffRate
    {
        return $this->rates[$scheme->value.'|'.$code] ?? null;
    }

    /** A Swiss tariff code of any of the given schemes (SWICO and SENS share one product field). */
    public function findAny(array $schemes, string $code): ?TariffRate
    {
        foreach ($schemes as $scheme) {
            $rate = $this->find($scheme, $code);

            if ($rate !== null) {
                return $rate;
            }
        }

        return null;
    }
}
