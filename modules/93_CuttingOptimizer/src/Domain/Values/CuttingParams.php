<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Values;

/**
 * Technological parameters of a cutting job (millimetres). Pure value object consumed by the solvers.
 */
final readonly class CuttingParams
{
    public function __construct(
        public float $kerf = 3.0,
        public float $headTrim = 0.0,
        public float $tailTrim = 0.0,
        public float $clampGrip = 0.0,
        public float $partSpacing = 0.0,
        public float $minRemnantLength = 800.0,
        public float $minRemnantWidth = 400.0,
        public float $minRemnantHeight = 0.0,
        public bool $remnantFirst = true,
        public bool $allow90 = true,
        public bool $enforceGrain = false,
        public int $seed = 1,
        public int $iterations = 60,
        public float $timeBudgetSeconds = 4.0,
    ) {}

    /**
     * @param  array<string, mixed>  $data  job columns (blade_kerf_mm, head_trim_mm, ...)
     */
    public static function fromArray(array $data): self
    {
        return new self(
            kerf: (float) ($data['blade_kerf_mm'] ?? 3),
            headTrim: (float) ($data['head_trim_mm'] ?? 0),
            tailTrim: (float) ($data['tail_trim_mm'] ?? 0),
            clampGrip: (float) ($data['clamp_grip_mm'] ?? 0),
            partSpacing: (float) ($data['part_spacing_mm'] ?? 0),
            minRemnantLength: (float) ($data['min_reusable_remnant_length_mm'] ?? 800),
            minRemnantWidth: (float) ($data['min_reusable_remnant_width_mm'] ?? 400),
            minRemnantHeight: (float) ($data['min_reusable_remnant_height_mm'] ?? 0),
            remnantFirst: (bool) ($data['remnant_priority_enabled'] ?? true),
            allow90: (bool) ($data['allow_90_deg_rotation'] ?? true),
            enforceGrain: (bool) ($data['enforce_grain_direction'] ?? false),
            seed: (int) ($data['seed'] ?? 1),
            iterations: max(0, (int) ($data['iterations'] ?? 60)),
            timeBudgetSeconds: (float) ($data['time_budget_seconds'] ?? 4.0),
        );
    }
}
