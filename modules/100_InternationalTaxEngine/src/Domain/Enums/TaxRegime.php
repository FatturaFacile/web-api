<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * Cross-border regime a line falls under.
 */
enum TaxRegime: string
{
    use HasValues;

    case None = 'none';
    case OssUnion = 'oss_union';
    case Ioss = 'ioss';
    case ChMailOrder = 'ch_mail_order';
}
