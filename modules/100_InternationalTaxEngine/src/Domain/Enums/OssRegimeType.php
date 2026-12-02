<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * Special scheme of an EU return: Union OSS (distance sales, TBE services) or IOSS (imports up to EUR 150).
 */
enum OssRegimeType: string
{
    use HasValues;

    case OssUnion = 'OSS_UNION';
    case Ioss = 'IOSS';
}
