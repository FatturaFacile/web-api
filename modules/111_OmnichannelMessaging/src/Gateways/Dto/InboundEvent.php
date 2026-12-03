<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways\Dto;

use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;

/**
 * A provider callback in the one shape the application understands: a delivery receipt (status), a text from the customer (message) or a tap on an
 * interactive button (button). `from` is the E.164 phone of the customer, or the chat id on Telegram.
 */
final readonly class InboundEvent
{
    public const string Message = 'message';

    public const string Status = 'status';

    public const string Button = 'button';

    public function __construct(
        public string $kind,
        public ?string $externalMessageId = null,
        public ?string $from = null,
        public ?string $text = null,
        public ?string $buttonId = null,
        public ?string $referencedExternalId = null,
        public ?DeliveryStatus $status = null,
        public ?string $failureReason = null,
        public ?int $timestamp = null,
    ) {}
}
