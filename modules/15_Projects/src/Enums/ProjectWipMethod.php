<?php

declare(strict_types=1);

namespace Modules\Projects\Enums;

enum ProjectWipMethod: string
{
    case PocCostToCost = 'poc_cost_to_cost';
    case CompletedContract = 'completed_contract';
    case InfraAnnualCost = 'infra_annual_cost';
}
