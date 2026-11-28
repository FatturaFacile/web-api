<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Origin of a billable expense of a horse.
 */
enum ExpenseSource: string
{
    use HasValues;

    case BOARDING = 'BOARDING';
    case VETERINARY = 'VETERINARY';
    case MEDICATION = 'MEDICATION';
    case FARRIER = 'FARRIER';
    case REPRODUCTION = 'REPRODUCTION';
    case OTHER = 'OTHER';
}
