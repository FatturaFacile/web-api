<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * Everything an approval card shows, already localised for the recipient. A card with a status line is a decided (or closed) card: it keeps the facts
 * and loses the comment field and the buttons.
 */
final readonly class ApprovalCardData
{
    /**
     * @param  array<string, string>  $labels  localised captions: title, document, party, amount, cost_center, requested_by, comment, comment_placeholder, approve, reject, open_document
     * @param  string|null  $outcome  approved, rejected or closed once the card is decided
     */
    public function __construct(
        public string $deliveryId,
        public string $locale,
        public string $docTypeLabel,
        public string $documentNumber,
        public string $partyName,
        public string $amount,
        public string $costCenter,
        public string $requesterName,
        public ?string $documentUrl,
        public ?string $pdfUrl,
        public array $labels,
        public ?string $statusLine = null,
        public ?string $outcome = null,
    ) {}

    public function decided(string $statusLine, string $outcome): self
    {
        return new self(
            $this->deliveryId, $this->locale, $this->docTypeLabel, $this->documentNumber, $this->partyName, $this->amount, $this->costCenter,
            $this->requesterName, $this->documentUrl, $this->pdfUrl, $this->labels, $statusLine, $outcome,
        );
    }

    public function isDecided(): bool
    {
        return $this->statusLine !== null;
    }
}
