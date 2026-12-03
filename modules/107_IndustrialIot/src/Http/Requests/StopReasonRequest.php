<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\IndustrialIot\Http\Requests\Concerns\IotRules;

/**
 * Reason code the operator gives for a stop.
 */
final class StopReasonRequest extends FormRequest
{
    use IotRules;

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
            'operator_reason_code' => $this->reasonRule(),
            'operator_notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
