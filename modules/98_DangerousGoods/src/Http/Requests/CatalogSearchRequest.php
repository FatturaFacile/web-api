<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Search of the UN catalogue by UN number, name, class, packing group and tunnel code.
 */
final class CatalogSearchRequest extends FormRequest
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
            'q' => ['nullable', 'string', 'max:100'],
            'hazard_class' => ['nullable', 'string', Rule::in(SaveUnCatalogEntryRequest::HAZARD_CLASSES)],
            'packing_group' => ['nullable', 'string', Rule::in(['I', 'II', 'III'])],
            'tunnel_code' => ['nullable', 'string', 'max:12'],
            'per_page' => ['nullable', 'integer', 'between:1,100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
