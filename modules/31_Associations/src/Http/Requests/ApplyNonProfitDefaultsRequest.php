<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Associations\Services\NonProfitDefaultsService;

final class ApplyNonProfitDefaultsRequest extends FormRequest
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
            'amounts' => ['sometimes', 'array:'.implode(',', array_keys(NonProfitDefaultsService::Categories))],
            'amounts.*' => ['regex:/^\d{1,10}(\.\d{1,2})?$/'],
            'family_discount_percentage' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'max:100'],
            'fund_templates' => ['sometimes', 'boolean'],
        ];
    }
}
