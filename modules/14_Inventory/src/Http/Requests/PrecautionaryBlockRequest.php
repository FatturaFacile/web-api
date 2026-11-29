<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\LotComplianceStatus;

final class PrecautionaryBlockRequest extends FormRequest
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
            'reason' => ['required', 'string', 'min:3', 'max:1000'],
            'compliance_status' => [
                'nullable',
                'string',
                Rule::in([
                    LotComplianceStatus::Quarantine->value,
                    LotComplianceStatus::Blocked->value,
                ]),
            ],
            'cascade_downstream' => ['nullable', 'boolean'],
        ];
    }
}
