<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Enums;

enum ProjectType: string
{
    case ClientBillable = 'ClientBillable';
    case InternalRAndD = 'InternalRAndD';
    case CapexInvestment = 'CapexInvestment';
}
