<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

/**
 * Risk of a permission scope as shown to the administrator on the pre-installation review.
 */
enum PluginRisk: string
{
    case Low = 'low';
    case Medium = 'medium';
    case High = 'high';
}
