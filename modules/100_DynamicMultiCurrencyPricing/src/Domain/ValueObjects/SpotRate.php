<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects;

/**
 * A resolved spot rate: 1 unit of `from` is `rate` units of `to`, as published by `source` on `effectiveDate`. `path` tells how it was
 * resolved: the stored pair (direct), its inverse, or a cross through EUR or CHF.
 */
final readonly class SpotRate
{
    public function __construct(
        public string $from,
        public string $to,
        public string $rate,
        public string $effectiveDate,
        public string $source,
        public string $path = 'direct',
    ) {}

    /**
     * @return array{from: string, to: string, rate: string, effective_date: string, source: string, path: string}
     */
    public function toArray(): array
    {
        return [
            'from' => $this->from,
            'to' => $this->to,
            'rate' => $this->rate,
            'effective_date' => $this->effectiveDate,
            'source' => $this->source,
            'path' => $this->path,
        ];
    }
}
