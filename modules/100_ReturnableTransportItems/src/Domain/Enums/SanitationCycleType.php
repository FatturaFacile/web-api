<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum SanitationCycleType: string
{
    use HasValues;

    case StandardWash = 'standard_wash';
    case HighTempSanitization = 'high_temp_sanitization';
    case ChemicalNeutralization = 'chemical_neutralization';
    case AllergenDecontamination = 'allergen_decontamination';
    case AdrPeriodicInspection25y = 'adr_periodic_inspection_2_5y';
    case AdrPeriodicInspection5y = 'adr_periodic_inspection_5y';

    public function isInspection(): bool
    {
        return $this === self::AdrPeriodicInspection25y || $this === self::AdrPeriodicInspection5y;
    }

    /** Months until the next periodic inspection that this cycle certifies (null for a wash). */
    public function inspectionValidityMonths(): ?int
    {
        return match ($this) {
            self::AdrPeriodicInspection25y => 30,
            self::AdrPeriodicInspection5y => 60,
            default => null,
        };
    }

    /** The cycle removes the chemical / allergen residue of the previous load. */
    public function clearsResidue(): bool
    {
        return $this === self::ChemicalNeutralization || $this === self::AllergenDecontamination || $this === self::HighTempSanitization;
    }

    /** The cycle counts as a cleaning (resets the use counter). */
    public function isCleaning(): bool
    {
        return ! $this->isInspection();
    }
}
