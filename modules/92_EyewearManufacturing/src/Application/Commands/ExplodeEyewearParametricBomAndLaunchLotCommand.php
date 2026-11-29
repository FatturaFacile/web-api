<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * Explosion of the parametric bill of materials for a quantity of frames and, unless it is a dry run, launch of the production lot with its subcontracting stages.
 */
final readonly class ExplodeEyewearParametricBomAndLaunchLotCommand
{
    public function __construct(
        public string $modelId,
        public string $colorwayId,
        public string $caliberId,
        public int $quantity,
        public ?string $lensType = null,
        public ?string $plannedStart = null,
        public array $stages = [],
        public bool $launch = true,
        public bool $allowShortfall = false,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            modelId: (string) $data['model_id'],
            colorwayId: (string) $data['colorway_id'],
            caliberId: (string) $data['caliber_id'],
            quantity: (int) $data['quantity'],
            lensType: isset($data['lens_type']) && $data['lens_type'] !== '' ? (string) $data['lens_type'] : null,
            plannedStart: isset($data['planned_start']) && $data['planned_start'] !== '' ? (string) $data['planned_start'] : null,
            stages: isset($data['stages']) && is_array($data['stages']) ? array_values($data['stages']) : [],
            launch: (bool) ($data['launch'] ?? true),
            allowShortfall: (bool) ($data['allow_shortfall'] ?? false),
            userId: $userId,
        );
    }
}
