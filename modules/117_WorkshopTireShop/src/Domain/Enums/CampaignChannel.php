<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Channel a campaign message leaves through.
 */
enum CampaignChannel: string
{
    use HasValues;

    case EMAIL = 'email';
    case SMS = 'sms';
    case WHATSAPP = 'whatsapp';
}
