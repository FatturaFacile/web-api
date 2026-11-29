<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests\Concerns;

use Illuminate\Validation\Rule;
use Modules\CuttingOptimizer\Domain\Enums\GrainDirection;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;

/**
 * Validation building blocks shared by the cutting optimizer requests.
 */
trait CuttingRules
{
    /**
     * Rules of one demand item under the given prefix (empty for a flat request, `items.*.` for a list).
     *
     * @return array<string, array<int, mixed>>
     */
    protected function itemRules(string $prefix = '', bool $required = true): array
    {
        $req = $required ? 'required' : 'sometimes';

        return [
            $prefix.'label' => ['nullable', 'string', 'max:120'],
            $prefix.'quantity' => [$req, 'integer', 'min:1', 'max:5000'],
            $prefix.'length_mm' => [$req, 'numeric', 'gt:0', 'max:100000'],
            $prefix.'width_mm' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            $prefix.'thickness_mm' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            $prefix.'contour_json' => ['nullable', 'array', 'min:3', 'max:2000'],
            $prefix.'contour_json.*' => ['array', 'size:2'],
            $prefix.'contour_json.*.*' => ['numeric'],
            $prefix.'left_angle_deg' => ['nullable', 'numeric', 'min:10', 'max:170'],
            $prefix.'right_angle_deg' => ['nullable', 'numeric', 'min:10', 'max:170'],
            $prefix.'grain_direction' => ['nullable', Rule::enum(GrainDirection::class)],
            $prefix.'assembly_position' => ['nullable', 'string', 'max:80'],
            $prefix.'customer_reference' => ['nullable', 'string', 'max:120'],
            $prefix.'source_reference' => ['nullable', 'string', 'max:80'],
        ];
    }

    /**
     * @return list<string>
     */
    protected function sourceTypes(): array
    {
        return [SourceType::PRODUCTION_ORDER->value, SourceType::QUOTE->value];
    }
}
