<?php

declare(strict_types=1);

namespace Modules\Customs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Payload to replace an origin certificate with a new one.
 */
final class ReplaceOriginCertificateRequest extends FormRequest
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
            'reason' => ['required', 'string', 'max:2000'],
            'issuing_authority' => ['sometimes', 'string', 'max:160'],
            'issuing_place' => ['nullable', 'string', 'max:120'],
            'issued_on' => ['nullable', 'date'],
            'transport_details' => ['nullable', 'string', 'max:2000'],
            'remarks' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
