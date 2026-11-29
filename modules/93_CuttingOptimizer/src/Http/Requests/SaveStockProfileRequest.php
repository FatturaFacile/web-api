<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;

/**
 * Create or change a commercial stock profile / sheet format.
 */
final class SaveStockProfileRequest extends FormRequest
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
            'code' => [$create ? 'required' : 'prohibited', 'string', 'max:40'],
            'name' => [$required, 'string', 'max:120'],
            'kind' => [$required, Rule::enum(StockKind::class)],
            'material' => [$required, 'string', 'max:60'],
            'alloy' => ['nullable', 'string', 'max:60'],
            'thickness_mm' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'finish' => ['nullable', 'string', 'max:60'],
            'color' => ['nullable', 'string', 'max:60'],
            'length_mm' => [$required, 'numeric', 'gt:0', 'max:100000'],
            'width_mm' => [Rule::requiredIf(fn (): bool => $this->input('kind') === StockKind::SHEET->value), 'nullable', 'numeric', 'min:0', 'max:100000'],
            'unit_cost' => ['nullable', 'numeric', 'min:0'],
            'available_quantity' => ['nullable', 'integer', 'min:0'],
            'product_id' => ['nullable', 'uuid'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
