<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Commands;

use Modules\OmnichannelMessaging\Gateways\Dto\InboundEvent;

/**
 * The verified callback of a provider, already translated into inbound events (receipts, texts, button taps).
 */
final readonly class ProcessInboundCustomerReplyWebhookCommand
{
    /**
     * @param  list<InboundEvent>  $events
     */
    public function __construct(public string $accountId, public array $events) {}
}
