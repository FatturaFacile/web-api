<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Separate progressive series of the notarial repertory.
 */
enum RepertorySeries: string
{
    use HasValues;

    case ATTI_TRA_VIVI = 'atti_tra_vivi';
    case ULTIMA_VOLONTA = 'ultima_volonta';
    case PROTESTI = 'protesti';
}
