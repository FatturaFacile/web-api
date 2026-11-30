<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Dto;

/**
 * A certified reply ready to be sent through the channel of an account.
 */
final readonly class OutboundMessage
{
    /**
     * @param  list<string>  $to
     * @param  list<array{name: string, mime: string, content: string}>  $attachments
     */
    public function __construct(
        public string $from,
        public array $to,
        public string $subject,
        public string $body,
        public array $attachments,
        public string $messageId,
        public ?string $inReplyTo = null,
    ) {}
}
