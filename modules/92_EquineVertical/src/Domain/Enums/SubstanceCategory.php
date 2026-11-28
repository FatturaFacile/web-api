<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Pharmacological category of a substance of the antidoping catalogue.
 */
enum SubstanceCategory: string
{
    use HasValues;

    case NSAID = 'NSAID';
    case CORTICOSTEROID = 'CORTICOSTEROID';
    case SEDATIVE = 'SEDATIVE';
    case ANTIBIOTIC = 'ANTIBIOTIC';
    case GASTRO = 'GASTRO';
    case OTHER = 'OTHER';
}
