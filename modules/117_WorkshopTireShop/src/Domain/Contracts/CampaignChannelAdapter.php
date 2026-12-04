<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;
use Modules\WorkshopTireShop\Domain\ValueObjects\CampaignMessage;

/**
 * A channel a campaign message leaves through (e-mail, SMS, WhatsApp hooks). The default adapters go through the communication module; the log adapter
 * only writes the message to the application log (installations without a configured channel).
 */
interface CampaignChannelAdapter
{
    public function channel(): CampaignChannel;

    /**
     * Sends the message; returns null on success or the reason of the failure.
     */
    public function send(CampaignMessage $message): ?string;
}
