<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Item of the instructional checklist of a dossier.
 */
enum ChecklistItemType: string
{
    use HasValues;

    case VISURA_STORICA = 'visura_storica';
    case ISPEZIONE_IPOTECARIA_VENTENNALE = 'ispezione_ipotecaria_ventennale';
    case APE = 'ape';
    case CDU = 'cdu';
    case PAYMENT_TRACE = 'payment_trace';
}
