<?php

declare(strict_types=1);

namespace Modules\Projects\Enums;

enum ProjectCostCategory: string
{
    case Materials = 'Materials';
    case ExternalServices = 'ExternalServices';
    case InternalLabor = 'InternalLabor';
    case Rentals = 'Rentals';
    case Travel = 'Travel';
}
