<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Dto;

/**
 * The new messages of an account and the cursor to continue from (IMAP UIDVALIDITY + last UID, or the API watermark).
 */
final readonly class FetchResult
{
    /**
     * @param  list<FetchedMessage>  $messages
     */
    public function __construct(
        public array $messages,
        public int $lastUid = 0,
        public ?int $uidValidity = null,
        public ?string $watermark = null,
    ) {}
}
