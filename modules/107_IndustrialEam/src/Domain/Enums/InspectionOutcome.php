<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum InspectionOutcome: string
{
    use HasValues;

    case Compliant = 'Compliant';
    case CompliantWithNotes = 'CompliantWithNotes';
    case NonCompliantBlocked = 'NonCompliantBlocked';

    public function blocksOperation(): bool
    {
        return $this === self::NonCompliantBlocked;
    }
}
