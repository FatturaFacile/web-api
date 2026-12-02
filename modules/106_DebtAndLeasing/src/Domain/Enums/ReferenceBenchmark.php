<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum ReferenceBenchmark: string
{
    use HasValues;

    case SARON = 'saron';
    case EURIBOR_3M = 'euribor_3m';
    case EURIBOR_6M = 'euribor_6m';
    case TEGM_IT = 'tegm_it';
}
