<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;

/**
 * Register or change a reusable remnant lot of the WMS.
 */
final class SaveRemnantRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');
        $required = $create ? 'required' : 'sometimes';

        return [
            'barcode' => [$create ? 'nullable' : 'prohibited', 'string', 'max:60'],
            'kind' => [$required, Rule::enum(StockKind::class)],
            'stock_profile_id' => ['nullable', 'uuid'],
            'sku' => ['nullable', 'string', 'max:60'],
            'material' => [$required, 'string', 'max:60'],
            'alloy' => ['nullable', 'string', 'max:60'],
            'length_mm' => [$required, 'numeric', 'gt:0', 'max:100000'],
            'width_mm' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'thickness_mm' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'finish' => ['nullable', 'string', 'max:60'],
            'color' => ['nullable', 'string', 'max:60'],
            'location' => ['nullable', 'string', 'max:80'],
            'warehouse_id' => ['nullable', 'uuid'],
            'unit_cost' => ['nullable', 'numeric', 'min:0'],
            'status' => [$create ? 'prohibited' : 'sometimes', Rule::enum(RemnantStatus::class)],
            'defect_zones' => ['nullable', 'array', 'max:200'],
            ...$this->zoneRules('defect_zones.*.'),
        ];
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    private function zoneRules(string $prefix): array
    {
        return [
            $prefix.'x' => ['required', 'numeric', 'min:0'],
            $prefix.'y' => ['required', 'numeric', 'min:0'],
            $prefix.'width' => ['required', 'numeric', 'gt:0'],
            $prefix.'height' => ['required', 'numeric', 'gt:0'],
            $prefix.'type' => ['nullable', 'string', 'max:30'],
        ];
    }
}
