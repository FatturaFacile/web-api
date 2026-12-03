<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum BulkRowStatus: string
{
    case Valid = 'valid';
    case Warning = 'warning';
    case Error = 'error';
    case Duplicate = 'duplicate';
}
