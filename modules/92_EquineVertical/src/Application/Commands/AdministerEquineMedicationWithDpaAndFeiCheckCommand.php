<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Administer a medication: DPA / NON-DPA guard, FEI antidoping clearance, exact milliliter deduction from the lot and the REV / OMedV record.
 */
final readonly class AdministerEquineMedicationWithDpaAndFeiCheckCommand
{
    public function __construct(
        public string $dossierId,
        public string $substanceCode,
        public string $route,
        public string $doseMl,
        public ?string $lotId,
        public ?string $visitId,
        public string $administeredAt,
        public ?string $prescriptionNote = null,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId): self
    {
        return new self(
            dossierId: (string) $data['dossier_id'],
            substanceCode: (string) $data['substance_code'],
            route: (string) $data['route'],
            doseMl: (string) $data['dose_ml'],
            lotId: isset($data['lot_id']) ? (string) $data['lot_id'] : null,
            visitId: isset($data['visit_id']) ? (string) $data['visit_id'] : null,
            administeredAt: (string) ($data['administered_at'] ?? now()->toIso8601String()),
            prescriptionNote: isset($data['prescription_note']) ? (string) $data['prescription_note'] : null,
            userId: $userId,
        );
    }
}
