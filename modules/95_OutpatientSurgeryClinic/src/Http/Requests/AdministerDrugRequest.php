<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OutpatientSurgeryClinic\Domain\Enums\DrugRoute;

/**
 * Drug or narcotic given during the procedure.
 */
final class AdministerDrugRequest extends FormRequest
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
            'drug_name' => ['required', 'string', 'max:160'],
            'atc_code' => ['nullable', 'string', 'max:12'],
            'lot_number' => ['nullable', 'string', 'max:40'],
            'quantity' => ['required', 'numeric', 'gt:0', 'max:100000'],
            'wasted_quantity' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'unit' => ['nullable', 'string', 'max:12'],
            'route' => ['required', Rule::enum(DrugRoute::class)],
            'is_narcotic' => ['nullable', 'boolean'],
            'administered_by_id' => ['required', 'uuid'],
            'witness_id' => ['nullable', 'uuid'],
            'administered_at' => ['nullable', 'date'],
        ];
    }
}
