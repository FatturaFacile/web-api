<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum RegistryScope: string
{
    case Auto = 'auto';
    case Switzerland = 'ch';
    case Italy = 'it';
    case EuVies = 'eu';
}
