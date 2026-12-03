<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways;

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Gateways\Dto\GatewayResult;
use Modules\OmnichannelMessaging\Gateways\Dto\InboundEvent;
use Modules\OmnichannelMessaging\Gateways\Dto\OutboundMessage;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * One messaging provider behind a common contract: send a message, check the credentials and translate the callbacks of the provider.
 */
interface OmnichannelGatewayInterface
{
    /**
     * @return list<ChannelType>
     */
    public function channels(): array;

    public function send(OmnichannelMessagingAccount $account, OutboundMessage $message): GatewayResult;

    public function testConnection(OmnichannelMessagingAccount $account): GatewayResult;

    /**
     * @param  array<string, mixed>  $payload  decoded body of a verified callback
     * @return list<InboundEvent>
     */
    public function parseWebhook(OmnichannelMessagingAccount $account, array $payload): array;
}
