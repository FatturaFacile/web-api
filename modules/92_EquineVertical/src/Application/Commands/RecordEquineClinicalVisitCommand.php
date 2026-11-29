<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Record a clinical visit (ambulatory, hospitalization, lameness exam, dentistry, pre-purchase exam).
 */
final readonly class RecordEquineClinicalVisitCommand
{
    /**
     * @param  array<string, int>|null  $lameness  AAEP grade 0-5 per limb (LF, RF, LH, RH)
     */
    public function __construct(
        public string $dossierId,
        public string $visitType,
        public string $visitedAt,
        public ?string $veterinarianName = null,
        public ?string $clinicalNotes = null,
        public ?array $lameness = null,
        public string $hospitalizationStatus = 'NONE',
        public ?string $admittedAt = null,
        public ?string $dischargedAt = null,
        public ?string $dischargeSummary = null,
        public float $feeNet = 0.0,
        public ?float $vatRate = null,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId): self
    {
        return new self(
            dossierId: (string) $data['dossier_id'],
            visitType: (string) $data['visit_type'],
            visitedAt: (string) $data['visited_at'],
            veterinarianName: isset($data['veterinarian_name']) ? (string) $data['veterinarian_name'] : null,
            clinicalNotes: isset($data['clinical_notes']) ? (string) $data['clinical_notes'] : null,
            lameness: isset($data['lameness']) ? array_map('intval', (array) $data['lameness']) : null,
            hospitalizationStatus: (string) ($data['hospitalization_status'] ?? 'NONE'),
            admittedAt: isset($data['admitted_at']) ? (string) $data['admitted_at'] : null,
            dischargedAt: isset($data['discharged_at']) ? (string) $data['discharged_at'] : null,
            dischargeSummary: isset($data['discharge_summary']) ? (string) $data['discharge_summary'] : null,
            feeNet: (float) ($data['fee_net'] ?? 0),
            vatRate: isset($data['vat_rate']) ? (float) $data['vat_rate'] : null,
            userId: $userId,
        );
    }
}
