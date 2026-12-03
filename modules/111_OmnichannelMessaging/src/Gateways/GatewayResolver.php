<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways;

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use RuntimeException;

/**
 * Finds the gateway that serves a channel type.
 */
final class GatewayResolver
{
    /** @var list<OmnichannelGatewayInterface> */
    private array $gateways;

    public function __construct(WhatsAppCloudApiGateway $whatsApp, TelegramBotGateway $telegram, SmsGatewayAdapter $sms)
    {
        $this->gateways = [$whatsApp, $telegram, $sms];
    }

    public function for(ChannelType $channel): OmnichannelGatewayInterface
    {
        foreach ($this->gateways as $gateway) {
            if (in_array($channel, $gateway->channels(), true)) {
                return $gateway;
            }
        }

        throw new RuntimeException("No gateway for channel [{$channel->value}].");
    }
}
