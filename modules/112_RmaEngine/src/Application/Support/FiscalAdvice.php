<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Support;

use Modules\RmaEngine\Domain\Enums\FiscalCountry;

/**
 * The fiscal treatment of the refund of one return: which document to issue (TD04 / Gutschrift / POS return receipt), the link to the original
 * document (DatiFattureCollegate, MWST reference) and the Art. 26 DPR 633/72 one-year VAT variation check for Italy.
 */
final readonly class FiscalAdvice
{
    public const string DocumentTd04 = 'TD04';

    public const string DocumentGutschrift = 'gutschrift';

    public const string DocumentPosReturn = 'pos_return_receipt';

    public const string DocumentNone = 'none';

    /**
     * @param  array<string, mixed>  $linkedDocument
     */
    public function __construct(
        public FiscalCountry $country,
        public string $documentType,
        public ?string $originalDocumentNumber,
        public ?string $originalDocumentDate,
        public int $daysElapsed,
        public bool $oneYearExceeded,
        public bool $vatRecoverable,
        public ?string $natura,
        public ?string $warningCode,
        public ?string $warningMessage,
        public array $linkedDocument,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'country' => $this->country->value,
            'document_type' => $this->documentType,
            'original_document_number' => $this->originalDocumentNumber,
            'original_document_date' => $this->originalDocumentDate,
            'days_elapsed' => $this->daysElapsed,
            'art26_one_year_exceeded' => $this->oneYearExceeded,
            'vat_recoverable' => $this->vatRecoverable,
            'natura' => $this->natura,
            'warning_code' => $this->warningCode,
            'warning_message' => $this->warningMessage,
            'linked_document' => $this->linkedDocument,
        ];
    }
}
