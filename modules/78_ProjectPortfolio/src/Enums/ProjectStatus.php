<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Enums;

enum ProjectStatus: string
{
    case Planning = 'Planning';
    case Active = 'Active';
    case OnHold = 'OnHold';
    case Completed = 'Completed';
    case Cancelled = 'Cancelled';
}
