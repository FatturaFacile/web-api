<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ConsumePartsRequest extends FormRequest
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
        return [
            'parts' => ['required', 'array', 'min:1', 'max:100'],
            'parts.*.warehouse_item_id' => ['required', 'uuid'],
            'parts.*.warehouse_id' => ['nullable', 'uuid'],
            'parts.*.consumed_qty' => ['required', 'numeric', 'gt:0'],
            'parts.*.unit_cost' => ['nullable', 'numeric', 'min:0'],
        ];
    }
}
