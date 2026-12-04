<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\SanitationCycleType;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Open a wash or an inspection cycle for a unit. */
final class OpenCycleRequest extends FormRequest
{
    use RtiRules;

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
            'rti_serialized_unit_id' => ['required', 'uuid', Rule::exists('rti_serialized_units', 'id')->where('tenant_id', $this->tenantId())],
            'cycle_type' => ['required', Rule::in(SanitationCycleType::values())],
            'start' => ['nullable', 'boolean'],
            'previous_product_id' => ['nullable', 'uuid'],
            'previous_hazard_or_allergen' => ['nullable', 'string', 'max:160'],
            'performed_by' => ['nullable', 'string', 'max:160'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
