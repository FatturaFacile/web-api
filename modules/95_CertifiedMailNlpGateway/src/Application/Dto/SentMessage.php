<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Dto;

/**
 * A message handed over to the certified channel: the Message-ID the receipts will refer to, the exact source that was sent and the platform reference.
 */
final readonly class SentMessage
{
    public function __construct(
        public string $messageId,
        public string $raw,
        public ?string $providerReference = null,
    ) {}
}
