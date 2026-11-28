<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Quality grade of a spare part, from the original service pack to the aftermarket in-cell panel.
 */
enum QualityTier: string
{
    use ListsValues;

    case OEM_ServicePack = 'OEM_ServicePack';
    case PulledOriginal = 'PulledOriginal';
    case Refurbished = 'Refurbished';
    case SoftOLED = 'SoftOLED';
    case InCell_Aftermarket = 'InCell_Aftermarket';
}
