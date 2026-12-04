<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Channels;

use Modules\Communication\Services\MessageDispatcher;
use Modules\WorkshopTireShop\Domain\Contracts\CampaignChannelAdapter;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;

/**
 * The adapter of each campaign channel: the communication module by default, the application log when workshop_tire_shop.campaign.dispatch_driver is "log".
 * Tests and installations bind their own adapters with `extend`.
 */
final class ChannelRegistry
{
    /** @var array<string, CampaignChannelAdapter> */
    private array $custom = [];

    public function __construct(private readonly MessageDispatcher $dispatcher)
    {
    }

    public function extend(CampaignChannelAdapter $adapter): void
    {
        $this->custom[$adapter->channel()->value] = $adapter;
    }

    public function adapter(CampaignChannel $channel): CampaignChannelAdapter
    {
        if (isset($this->custom[$channel->value])) {
            return $this->custom[$channel->value];
        }

        return (string) config('workshop_tire_shop.campaign.dispatch_driver', 'communication') === 'log'
            ? new LogChannelAdapter($channel)
            : new CommunicationChannelAdapter($this->dispatcher, $channel);
    }
}
