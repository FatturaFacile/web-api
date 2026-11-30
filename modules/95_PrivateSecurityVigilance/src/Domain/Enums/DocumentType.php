<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Enums;

use Modules\PrivateSecurityVigilance\Domain\Enums\Concerns\HasValues;

/**
 * Mandatory regulatory documents of a guard.
 */
enum DocumentType: string
{
    use HasValues;

    case PREFECTURAL_DECREE = 'prefectural_decree';
    case FIREARM_CARRY_LICENSE = 'firearm_carry_license';
    case MEDICAL_FITNESS_CERTIFICATE = 'medical_fitness_certificate';
    case SHOOTING_RANGE_QUALIFICATION = 'shooting_range_qualification';
    case CRIMINAL_RECORD_CLEARANCE = 'criminal_record_clearance';
    case VSSU_TRAINING_CERTIFICATE = 'vssu_training_certificate';
}
