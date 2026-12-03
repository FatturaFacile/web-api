<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Enums;

enum BillingModel: string
{
    case TimeAndMaterials = 'TimeAndMaterials';
    case FixedPrice = 'FixedPrice';
    case SalProgress = 'SalProgress';
    case Retainer = 'Retainer';
}
