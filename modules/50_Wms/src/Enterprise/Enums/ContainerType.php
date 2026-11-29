<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Enums;

/**
 * Packaging / container type of a load unit, with the tare weight and the footprint (cm) used when none is given.
 */
enum ContainerType: string
{
    case EuroPallet = 'euro_pallet';
    case IndustrialPallet = 'industrial_pallet';
    case RollCage = 'roll_cage';
    case Carton = 'carton';
    case Tote = 'tote';
    case Ibc = 'ibc';
    case Drum = 'drum';
    case Custom = 'custom';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function tareKg(): string
    {
        return match ($this) {
            self::EuroPallet => '25.000',
            self::IndustrialPallet => '30.000',
            self::RollCage => '35.000',
            self::Carton => '0.200',
            self::Tote => '1.500',
            self::Ibc => '60.000',
            self::Drum => '15.000',
            self::Custom => '0.000',
        };
    }

    /**
     * Length and width in centimetres, null for a container without a standard footprint.
     *
     * @return array{length_cm: string, width_cm: string}|null
     */
    public function footprint(): ?array
    {
        return match ($this) {
            self::EuroPallet => ['length_cm' => '120.00', 'width_cm' => '80.00'],
            self::IndustrialPallet => ['length_cm' => '120.00', 'width_cm' => '100.00'],
            self::RollCage => ['length_cm' => '80.00', 'width_cm' => '70.00'],
            self::Tote => ['length_cm' => '60.00', 'width_cm' => '40.00'],
            self::Ibc => ['length_cm' => '120.00', 'width_cm' => '100.00'],
            self::Drum => ['length_cm' => '60.00', 'width_cm' => '60.00'],
            default => null,
        };
    }

    /**
     * Whether the container is a pallet-like carrier that may hold other containers.
     */
    public function isCarrier(): bool
    {
        return in_array($this, [self::EuroPallet, self::IndustrialPallet, self::RollCage, self::Custom], true);
    }
}
