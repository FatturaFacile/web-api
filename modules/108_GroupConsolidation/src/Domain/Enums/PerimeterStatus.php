<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Life cycle of a consolidation perimeter: inputs are editable until the run, the run translates and eliminates, finalizing locks everything.
 */
enum PerimeterStatus: string
{
    use ListsValues;

    case Draft = 'draft';
    case Translated = 'translated';
    case Eliminated = 'eliminated';
    case Finalized = 'finalized';

}
