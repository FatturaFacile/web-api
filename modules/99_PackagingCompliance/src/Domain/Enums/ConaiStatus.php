<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * CONAI status of a customer: decides whether the environmental contribution is charged, exposed on the document or exempted (Mod. 6.5 plafond).
 */
enum ConaiStatus: string
{
    use HasValues;

    case StandardUtilizzatore = 'STANDARD_UTILIZZATORE';
    case ProduttorePrimoCessionario = 'PRODUTTORE_PRIMO_CESSIONARIO';
    case EsportatoreAbitualeMod65 = 'ESPORTATORE_ABITUALE_MOD_6_5';
    case PiccoloCommerciante = 'PICCOLO_COMMERCIANTE';
    case Exempt = 'EXEMPT';
}
