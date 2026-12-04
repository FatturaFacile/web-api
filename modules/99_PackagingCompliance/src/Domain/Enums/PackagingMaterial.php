<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Material of a packaging. The value is also the CONAI tariff code of the material (plastic in the differentiated bands A1, A2, B1, B2 and C).
 */
enum PackagingMaterial: string
{
    use HasValues;

    case Steel = 'STEEL';
    case Aluminum = 'ALUMINUM';
    case Paper = 'PAPER';
    case Wood = 'WOOD';
    case PlasticA1 = 'PLASTIC_A1';
    case PlasticA2 = 'PLASTIC_A2';
    case PlasticB1 = 'PLASTIC_B1';
    case PlasticB2 = 'PLASTIC_B2';
    case PlasticC = 'PLASTIC_C';
    case Glass = 'GLASS';
    case Composite = 'COMPOSITE';
    case Bioplastic = 'BIOPLASTIC';
    case None = 'NONE';
}
