<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

/**
 * Technical data of a vehicle as a registry connector answers it.
 */
final readonly class VehicleSpec
{
    /**
     * @param  list<string>  $approvedTireSizes
     */
    public function __construct(
        public ?string $licensePlate,
        public ?string $vinNumber,
        public ?string $typeApprovalCode,
        public string $countryCode,
        public string $vehicleClass,
        public string $make,
        public string $model,
        public ?string $version,
        public ?string $engineCode,
        public ?string $fuelType,
        public ?int $kwPower,
        public ?string $firstRegistrationDate,
        public array $approvedTireSizes,
        public string $source,
        public bool $isMock = false,
    ) {
    }

    /**
     * @param  list<string>  $sizes
     */
    public function withTireSizes(array $sizes): self
    {
        return new self(
            $this->licensePlate, $this->vinNumber, $this->typeApprovalCode, $this->countryCode, $this->vehicleClass, $this->make, $this->model, $this->version,
            $this->engineCode, $this->fuelType, $this->kwPower, $this->firstRegistrationDate, array_values(array_unique($sizes)), $this->source, $this->isMock,
        );
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'license_plate' => $this->licensePlate, 'vin_number' => $this->vinNumber, 'swiss_type_approval_code' => $this->typeApprovalCode,
            'country_code' => $this->countryCode, 'vehicle_class' => $this->vehicleClass, 'make' => $this->make, 'model' => $this->model,
            'version' => $this->version, 'engine_code' => $this->engineCode, 'fuel_type' => $this->fuelType, 'kw_power' => $this->kwPower,
            'first_registration_date' => $this->firstRegistrationDate, 'approved_tire_sizes' => $this->approvedTireSizes,
            'source' => $this->source, 'is_mock' => $this->isMock,
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        return new self(
            $data['license_plate'] ?? null, $data['vin_number'] ?? null, $data['swiss_type_approval_code'] ?? null, (string) ($data['country_code'] ?? 'CH'),
            (string) ($data['vehicle_class'] ?? 'passenger'), (string) ($data['make'] ?? ''), (string) ($data['model'] ?? ''), $data['version'] ?? null,
            $data['engine_code'] ?? null, $data['fuel_type'] ?? null, isset($data['kw_power']) ? (int) $data['kw_power'] : null, $data['first_registration_date'] ?? null,
            array_values(array_map('strval', (array) ($data['approved_tire_sizes'] ?? []))), (string) ($data['source'] ?? 'cache'), (bool) ($data['is_mock'] ?? false),
        );
    }
}
