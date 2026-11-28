<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * Completion of a stage of a lot at a workshop and hand over of the good frames to the next one (with the triangulation delivery note when it goes workshop to workshop).
 */
final readonly class TransferSubcontractStageCommand
{
    public function __construct(
        public string $lotId,
        public string $stageId,
        public int $quantityOut,
        public ?int $scrapQuantity = null,
        public ?string $nextSubcontractorId = null,
        public bool $direct = true,
        public ?string $notes = null,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            lotId: (string) $data['lot_id'],
            stageId: (string) $data['stage_id'],
            quantityOut: (int) $data['quantity_out'],
            scrapQuantity: isset($data['scrap_quantity']) && $data['scrap_quantity'] !== '' ? (int) $data['scrap_quantity'] : null,
            nextSubcontractorId: isset($data['next_subcontractor_contact_id']) && $data['next_subcontractor_contact_id'] !== '' ? (string) $data['next_subcontractor_contact_id'] : null,
            direct: (bool) ($data['direct'] ?? true),
            notes: isset($data['notes']) && $data['notes'] !== '' ? (string) $data['notes'] : null,
            userId: $userId,
        );
    }
}
