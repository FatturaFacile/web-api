<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Dto;

/** A document number allocated from a sectional sequence. */
final readonly class AllocatedDocumentNumber
{
    public function __construct(
        public string $sequenceId,
        public string $branchId,
        public string $branchCode,
        public string $documentType,
        public int $fiscalYear,
        public int $number,
        public string $formattedNumber,
        public string $documentDate,
        public ?string $sdiSeriesCode,
        public ?string $documentTypeCode,
        public ?string $activityCode,
    ) {}

    /**
     * @return array<string, int|string|null>
     */
    public function toArray(): array
    {
        return [
            'sequence_id' => $this->sequenceId,
            'branch_id' => $this->branchId,
            'branch_code' => $this->branchCode,
            'document_type' => $this->documentType,
            'fiscal_year' => $this->fiscalYear,
            'number' => $this->number,
            'formatted_number' => $this->formattedNumber,
            'document_date' => $this->documentDate,
            'sdi_series_code' => $this->sdiSeriesCode,
            'document_type_code' => $this->documentTypeCode,
            'activity_code' => $this->activityCode,
        ];
    }
}
