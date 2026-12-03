<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Enums;

enum WbsNodeType: string
{
    case Phase = 'Phase';
    case Deliverable = 'Deliverable';
    case WorkPackage = 'WorkPackage';
    case Milestone = 'Milestone';
}
