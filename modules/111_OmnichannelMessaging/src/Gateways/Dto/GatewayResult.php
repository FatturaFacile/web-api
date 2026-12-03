<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways\Dto;

use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;

/**
 * Outcome of one call to a gateway. A retryable failure (timeout, 429, 5xx) is worth another attempt by the queue; a permanent one (invalid token,
 * number not on WhatsApp, template rejected) is not.
 */
final readonly class GatewayResult
{
    private function __construct(
        public bool $ok,
        public ?string $externalMessageId,
        public DeliveryStatus $status,
        public ?string $error,
        public bool $retryable,
        public string $credits,
    ) {}

    public static function accepted(?string $externalMessageId, DeliveryStatus $status = DeliveryStatus::Sent, string $credits = '0.0000'): self
    {
        return new self(true, $externalMessageId, $status, null, false, $credits);
    }

    public static function failed(string $error, bool $retryable = false): self
    {
        return new self(false, null, DeliveryStatus::Failed, $error, $retryable, '0.0000');
    }
}
