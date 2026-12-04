<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

/**
 * A reminder message ready to leave through a channel.
 */
final readonly class CampaignMessage
{
    public function __construct(
        public string $recipient,
        public string $subject,
        public string $body,
        public string $locale,
        public string $documentId,
        public string $tenantId,
    ) {
    }
}
