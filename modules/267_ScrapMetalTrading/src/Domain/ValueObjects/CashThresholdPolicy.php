<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\ValueObjects;

final readonly class CashThresholdPolicy
{
    public function __construct(
        public string $currency = 'EUR',
        public float $maxCashAmount = 999.99,
        public string $statutoryReference = 'D.Lgs. 231/2007 & L. 197/2022',
    ) {}

    public static function forCurrency(string $currency): self
    {
        return match (strtoupper($currency)) {
            'CHF' => new self('CHF', 9999.99, 'GwG / MLA Art. 3'),
            default => new self('EUR', 4999.99, 'D.Lgs. 231/2007 Art. 49'),
        };
    }
}
