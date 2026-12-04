<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Dto;

/**
 * A message read from a certified channel: the raw RFC 822 source and, for the Swiss platforms, the proof receipts the platform reports next to it.
 */
final readonly class FetchedMessage
{
    /**
     * @param  list<array{type: string, issued_at: ?string, token: ?string, reference: ?string}>  $receipts  platform receipts (type is a ReceiptType value)
     */
    public function __construct(
        public string $raw,
        public ?int $uid = null,
        public ?string $externalId = null,
        public array $receipts = [],
    ) {}
}
