<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Mime;

use DateTimeImmutable;

/**
 * A certified message taken apart: the transport headers of the provider, the files of the PEC envelope (daticert.xml, postacert.eml, smime.p7s) and the
 * content the sender wrote (headers, text and attachments of the inner message).
 */
final readonly class ParsedEnvelope
{
    /**
     * @param  array<string, string>  $headers  transport (outer) headers, lower-case names
     * @param  list<string>  $to
     * @param  array<string, string>  $innerHeaders  headers of postacert.eml (the message as the sender wrote it), empty for a non-PEC message
     * @param  list<array{name: string, mime: string, content: string, inline: bool}>  $attachments  files of the sender, envelope files excluded
     */
    public function __construct(
        public array $headers,
        public ?string $messageId,
        public ?string $subject,
        public ?string $from,
        public array $to,
        public ?DateTimeImmutable $date,
        public string $bodyText,
        public bool $certified,
        public ?string $receiptHeader,
        public ?string $referencedMessageId,
        public ?string $daticertXml,
        public ?string $postacert,
        public ?string $signature,
        public array $innerHeaders,
        public array $attachments,
        public bool $signed,
    ) {}
}
