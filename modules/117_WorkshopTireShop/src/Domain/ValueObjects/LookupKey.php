<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\LookupKeyType;

/**
 * The normalised key of a vehicle registry lookup: a license plate (Italian AA000AA, Swiss "TI 123456"), a VIN or a type approval code.
 */
final readonly class LookupKey
{
    private function __construct(public LookupKeyType $type, public string $value, public ?CountryCode $country = null)
    {
    }

    /**
     * @param  LookupKeyType|null  $type  when null the kind is detected from the value
     */
    public static function from(string $raw, ?LookupKeyType $type = null): self
    {
        $normalized = self::normalize($raw);
        $type ??= self::detect($normalized);

        return match ($type) {
            LookupKeyType::PLATE => new self($type, $normalized, self::plateCountry($normalized)),
            LookupKeyType::VIN => new self($type, $normalized),
            LookupKeyType::TYPE_APPROVAL => new self($type, $normalized),
        };
    }

    /**
     * Uppercase, without spaces, dots and dashes: "ti 123.456" and "TI-123456" are the same plate.
     */
    public static function normalize(string $raw): string
    {
        return strtoupper((string) preg_replace('/[\s.\-]+/', '', $raw));
    }

    public static function isItalianPlate(string $normalized): bool
    {
        return preg_match('/^[A-Z]{2}\d{3}[A-Z]{2}$/', $normalized) === 1;
    }

    public static function isSwissPlate(string $normalized): bool
    {
        return preg_match('/^[A-Z]{2}\d{1,6}$/', $normalized) === 1;
    }

    public static function isVin(string $normalized): bool
    {
        return preg_match('/^[A-HJ-NPR-Z0-9]{17}$/', $normalized) === 1;
    }

    public function cacheKey(): string
    {
        return $this->type->value.':'.$this->value;
    }

    private static function detect(string $normalized): LookupKeyType
    {
        return match (true) {
            self::isVin($normalized) => LookupKeyType::VIN,
            self::isItalianPlate($normalized), self::isSwissPlate($normalized) => LookupKeyType::PLATE,
            default => LookupKeyType::TYPE_APPROVAL,
        };
    }

    private static function plateCountry(string $normalized): ?CountryCode
    {
        return match (true) {
            self::isItalianPlate($normalized) => CountryCode::IT,
            self::isSwissPlate($normalized) => CountryCode::CH,
            default => null,
        };
    }
}
