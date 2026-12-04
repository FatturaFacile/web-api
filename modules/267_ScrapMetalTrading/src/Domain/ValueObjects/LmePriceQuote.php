<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\ValueObjects;

use InvalidArgumentException;

final readonly class LmePriceQuote
{
    public function __construct(
        public string $metalCode,
        public float $priceUsdPerTon,
        public float $eurUsdRate,
        public float $eurChfRate,
        public string $quoteDate,
    ) {
        if ($priceUsdPerTon < 0) {
            throw new InvalidArgumentException('LME price must be non-negative.');
        }
        if ($eurUsdRate <= 0 || $eurChfRate <= 0) {
            throw new InvalidArgumentException('FX rates must be positive.');
        }
    }

    public function pricePerKgInCurrency(string $currency): float
    {
        $priceEurPerTon = $this->priceUsdPerTon / $this->eurUsdRate;
        $pricePerTon = match (strtoupper($currency)) {
            'EUR' => $priceEurPerTon,
            'CHF' => $priceEurPerTon * $this->eurChfRate,
            'USD' => $this->priceUsdPerTon,
            default => throw new InvalidArgumentException("Unsupported currency: {$currency}"),
        };

        return round($pricePerTon / 1000.0, 4);
    }
}
