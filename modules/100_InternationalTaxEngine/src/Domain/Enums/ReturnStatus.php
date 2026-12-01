<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a quarterly OSS / IOSS return.
 */
enum ReturnStatus: string
{
    use HasValues;

    case Draft = 'draft';
    case Validated = 'validated';
    case Exported = 'exported';
    case Submitted = 'submitted';
}
