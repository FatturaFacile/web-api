<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\ToleranceScope;

/**
 * Create or change the delivery tolerance of a scope (tenant default, supplier, item or order line).
 */
final class SaveToleranceSettingRequest extends FormRequest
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
            'scope_type' => ['required', Rule::in(ToleranceScope::values())],
            'scope_id' => ['nullable', 'required_unless:scope_type,'.ToleranceScope::Tenant->value, 'uuid'],
            'over_delivery_tolerance_pct' => ['required', 'numeric', 'min:0', 'max:100'],
            'under_delivery_tolerance_pct' => ['required', 'numeric', 'min:0', 'max:100'],
            'enforcement_mode' => ['required', Rule::enum(EnforcementMode::class)],
        ];
    }
}
