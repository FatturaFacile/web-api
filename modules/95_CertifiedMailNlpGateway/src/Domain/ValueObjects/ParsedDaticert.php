<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\ValueObjects;

use DateTimeImmutable;

/**
 * Structured content of the daticert.xml of a PEC envelope or receipt.
 */
final readonly class ParsedDaticert
{
    /**
     * @param  list<string>  $recipients
     */
    public function __construct(
        public string $type,
        public string $error,
        public ?string $identifier,
        public ?string $messageId,
        public ?string $issuer,
        public ?DateTimeImmutable $issuedAt,
        public ?string $subject,
        public ?string $sender,
        public array $recipients,
        public ?string $receiptMode,
        public ?string $delivery,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'identificativo' => $this->identifier, 'tipo' => $this->type, 'errore' => $this->error, 'gestore_emittente' => $this->issuer,
            'data' => $this->issuedAt?->format('Y-m-d'), 'ora' => $this->issuedAt?->format('H:i:s'), 'data_ora' => $this->issuedAt?->format(DATE_ATOM),
            'oggetto' => $this->subject, 'mittente' => $this->sender, 'destinatari' => $this->recipients, 'msgid' => $this->messageId,
            'ricevuta' => $this->receiptMode, 'consegna' => $this->delivery,
        ];
    }
}
