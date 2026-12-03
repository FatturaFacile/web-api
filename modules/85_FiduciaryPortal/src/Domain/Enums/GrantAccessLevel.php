<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Domain\Enums;

enum GrantAccessLevel: string
{
    case Read = 'read';
    case Write = 'write';
}
