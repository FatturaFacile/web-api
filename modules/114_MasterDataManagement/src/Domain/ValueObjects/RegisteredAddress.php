<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\ValueObjects;

/**
 * Registered office address as certified by a registry. `postalCode` is the CAP in Italy and the NPA in Switzerland; `region` is the
 * province (IT) or the canton (CH).
 */
final readonly class RegisteredAddress
{
    public function __construct(
        public ?string $street = null,
        public ?string $houseNumber = null,
        public ?string $postalCode = null,
        public ?string $city = null,
        public ?string $region = null,
        public ?string $countryIso = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        $text = static fn (string $key): ?string => isset($data[$key]) && trim((string) $data[$key]) !== '' ? trim((string) $data[$key]) : null;

        return new self($text('street'), $text('house_number'), $text('postal_code'), $text('city'), $text('region'), $text('country_iso'));
    }

    /**
     * Number of address parts the registry certified (the country alone does not count), to keep the fuller of two answers about the same company.
     */
    public function completeness(): int
    {
        return count(array_filter([$this->street, $this->houseNumber, $this->postalCode, $this->city, $this->region], static fn (?string $part): bool => $part !== null));
    }

    /**
     * @return array{street: string|null, house_number: string|null, postal_code: string|null, city: string|null, region: string|null, country_iso: string|null}
     */
    public function toArray(): array
    {
        return [
            'street' => $this->street,
            'house_number' => $this->houseNumber,
            'postal_code' => $this->postalCode,
            'city' => $this->city,
            'region' => $this->region,
            'country_iso' => $this->countryIso,
        ];
    }
}
