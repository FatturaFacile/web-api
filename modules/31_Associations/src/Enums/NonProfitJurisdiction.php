<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * Legal system that rules the tax treatment of donations and the payment notices of the fees.
 */
enum NonProfitJurisdiction: string
{
    case Switzerland = 'CH';
    case Italy = 'IT';
}
