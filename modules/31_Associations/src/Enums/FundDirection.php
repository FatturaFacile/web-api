<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * Direction of a movement of a fund.
 */
enum FundDirection: string
{
    case Inflow = 'inflow';
    case Outflow = 'outflow';
}
