<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Channels;

use Illuminate\Support\Facades\Log;
use Modules\WorkshopTireShop\Domain\Contracts\CampaignChannelAdapter;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;
use Modules\WorkshopTireShop\Domain\ValueObjects\CampaignMessage;

/**
 * Fallback adapter (workshop_tire_shop.campaign.dispatch_driver = log): writes the reminder to the application log instead of sending it.
 */
final readonly class LogChannelAdapter implements CampaignChannelAdapter
{
    public function __construct(private CampaignChannel $channel)
    {
    }

    public function channel(): CampaignChannel
    {
        return $this->channel;
    }

    public function send(CampaignMessage $message): ?string
    {
        Log::info('Workshop tire shop reminder (log channel).', ['channel' => $this->channel->value, 'document_id' => $message->documentId, 'subject' => $message->subject]);

        return null;
    }
}
