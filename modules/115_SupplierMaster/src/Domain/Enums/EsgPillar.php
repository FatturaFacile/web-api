<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\Enums;

/**
 * Pillars of the qualification questionnaire: environmental, social, governance and operational / financial compliance.
 */
enum EsgPillar: string
{
    case Environmental = 'E';
    case Social = 'S';
    case Governance = 'G';
    case Compliance = 'C';
}
