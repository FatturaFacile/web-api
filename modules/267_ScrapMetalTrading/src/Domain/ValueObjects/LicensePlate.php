<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\ValueObjects;

use InvalidArgumentException;

final readonly class LicensePlate
{
    public string $normalized;

    public function __construct(
        public string $plateNumber,
        public string $countryCode = 'IT',
    ) {
        $cleaned = strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', $plateNumber));
        if ($cleaned === '' || strlen($cleaned) > 16) {
            throw new InvalidArgumentException('Invalid license plate format.');
        }
        $this->normalized = $cleaned;
    }
}
