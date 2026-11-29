<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Delivery channel of a customer message.
 */
enum NotifyChannel: string
{
    use ListsValues;

    case SMS = 'sms';
    case WHATSAPP = 'whatsapp';
    case EMAIL = 'email';
}
