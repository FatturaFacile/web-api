<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Periodic declaration form: the CONAI forms (Italy) and the Swiss consortium reports.
 */
enum DeclarationForm: string
{
    use HasValues;

    case ConaiMod61 = 'CONAI_MOD_6_1';
    case ConaiMod62 = 'CONAI_MOD_6_2';
    case ConaiMod65Summary = 'CONAI_MOD_6_5_SUMMARY';
    case ConaiMod610 = 'CONAI_MOD_6_10';
    case Swico = 'SWICO';
    case Sens = 'SENS';
    case Inobat = 'INOBAT';
    case VetroSwiss = 'VETROSWISS';

    public function country(): string
    {
        return match ($this) {
            self::ConaiMod61, self::ConaiMod62, self::ConaiMod65Summary, self::ConaiMod610 => 'IT',
            default => 'CH',
        };
    }

    public function scheme(): TariffScheme
    {
        return match ($this) {
            self::ConaiMod61, self::ConaiMod62, self::ConaiMod65Summary, self::ConaiMod610 => TariffScheme::Conai,
            self::Swico => TariffScheme::Swico,
            self::Sens => TariffScheme::Sens,
            self::Inobat => TariffScheme::Inobat,
            self::VetroSwiss => TariffScheme::VetroSwiss,
        };
    }

    /**
     * @return list<self>
     */
    public static function forCountry(string $country): array
    {
        return array_values(array_filter(self::cases(), static fn (self $form): bool => $form->country() === strtoupper($country)));
    }
}
