<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Verification of the delivery and interconnection of the asset.
 */
final class InterconnectionRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'date' => ['required', 'date'],
            'verified' => ['required', 'boolean'],
            'iot_device_id' => ['nullable', 'uuid'],
        ];
    }
}
