<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Enums;

enum DependencyType: string
{
    case FS = 'FS';
    case SS = 'SS';
    case FF = 'FF';
    case SF = 'SF';
}
