<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Channels;

use Illuminate\Validation\ValidationException;
use Modules\Communication\DTOs\DeliveryMessage;
use Modules\Communication\Services\MessageDispatcher;
use Modules\WorkshopTireShop\Domain\Contracts\CampaignChannelAdapter;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;
use Modules\WorkshopTireShop\Domain\ValueObjects\CampaignMessage;

/**
 * Sends a campaign message through the communication module (e-mail, SMS, WhatsApp): the channel settings and drivers of the company apply and the
 * delivery is logged there.
 */
final readonly class CommunicationChannelAdapter implements CampaignChannelAdapter
{
    public function __construct(private MessageDispatcher $dispatcher, private CampaignChannel $channel)
    {
    }

    public function channel(): CampaignChannel
    {
        return $this->channel;
    }

    public function send(CampaignMessage $message): ?string
    {
        $name = $this->channel->value;

        try {
            $settings = $this->dispatcher->settings($name);
        } catch (ValidationException) {
            return 'channel_disabled';
        }

        $log = $this->dispatcher->dispatch($name, new DeliveryMessage($name, $message->recipient, $message->subject, $message->body), [
            'tenant_id' => $message->tenantId,
            'document_type' => 'workshop_tire_shop_campaign',
            'document_id' => $message->documentId,
            'message_type' => 'workshop_tire_shop_reminder',
            'locale' => $message->locale,
        ], $settings);

        return $log->status === 'failed' ? (string) ($log->error ?: 'delivery_failed') : null;
    }
}
