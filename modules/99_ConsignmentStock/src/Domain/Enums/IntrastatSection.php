<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

/** INTRASTAT sections of the call-off stock movements: dispatches (INTRA 1-sexies) and receipts (INTRA 2-quinquies). */
enum IntrastatSection: string
{
    use HasValues;

    case Intra1Sexies = 'intra_1_sexies';
    case Intra2Quinquies = 'intra_2_quinquies';
}
