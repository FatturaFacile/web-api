<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

/**
 * Italian tax credit programme under which a machine was bought; the sworn appraisal (perizia giurata) must stay valid for the credit to be preserved.
 */
enum TaxCreditProgram: string
{
    use HasValues;

    case None = 'none';
    case Industria40 = 'industria_4_0';
    case Transizione50 = 'transizione_5_0';

    public function isActive(): bool
    {
        return $this !== self::None;
    }
}
