<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;

/**
 * Everything a telecom and privacy strategy needs to decide whether a message may leave: the recipient, the channel, the category of the message and
 * what the recipient agreed to. Plain values only, so the domain stays free of Eloquent.
 */
final readonly class ComplianceContext
{
    public function __construct(
        public ?string $phoneE164,
        public ChannelType $channel,
        public MessageCategory $category,
        public bool $utilityOptIn,
        public bool $marketingOptIn,
        public bool $optedOut,
        public bool $hasTransactionalRelationship,
        public ?string $alphanumericSenderId = null,
        public ?string $agcomRegistrationCode = null,
        public ?string $certifiedNumericSender = null,
    ) {}
}
