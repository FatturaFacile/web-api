<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

/**
 * Puts a set of four tires (with or without rims) into the tire hotel.
 */
final readonly class CheckInTireSetToHotelCommand
{
    /**
     * @param  array<string, float|null>  $treadDepths  millimetres by wheel position value (fl, fr, rl, rr)
     */
    public function __construct(
        public string $vehicleId,
        public string $seasonType,
        public string $tireSize,
        public ?string $tireBrand,
        public ?string $tireModel,
        public ?string $dotCode,
        public array $treadDepths,
        public bool $withRims,
        public string $rimType,
        public ?string $rimConditionNotes,
        public ?string $storageFeeTariffId,
        public ?string $binId,
        public ?string $notes,
        public ?string $customerId,
        public ?string $userId,
        public string $locale,
    ) {
    }

    /**
     * @param  array<string, mixed>  $data  validated request
     */
    public static function fromValidated(array $data, ?string $userId, string $locale): self
    {
        $depth = static fn (string $key): ?float => isset($data[$key]) && $data[$key] !== '' ? (float) $data[$key] : null;

        return new self(
            (string) $data['vehicle_id'],
            (string) $data['season_type'],
            trim((string) $data['tire_size']),
            $data['tire_brand'] ?? null,
            $data['tire_model'] ?? null,
            isset($data['dot_code']) ? strtoupper((string) $data['dot_code']) : null,
            ['fl' => $depth('tread_depth_fl_mm'), 'fr' => $depth('tread_depth_fr_mm'), 'rl' => $depth('tread_depth_rl_mm'), 'rr' => $depth('tread_depth_rr_mm')],
            (bool) ($data['with_rims'] ?? false),
            (string) ($data['rim_type'] ?? ((bool) ($data['with_rims'] ?? false) ? 'alloy' : 'none')),
            $data['rim_condition_notes'] ?? null,
            $data['storage_fee_tariff_id'] ?? null,
            $data['warehouse_location_bin_id'] ?? null,
            $data['notes'] ?? null,
            $data['customer_id'] ?? null,
            $userId,
            $locale,
        );
    }
}
