<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Qualified electronic signature (FEQ) metadata of the commission president.
 */
final class CloseMinutesRequest extends FormRequest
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
            'signer_name' => ['required', 'string', 'max:160'],
            'certificate_serial' => ['required', 'string', 'max:80'],
            'certificate_issuer' => ['required', 'string', 'max:160'],
            'confirm' => ['required', 'accepted'],
        ];
    }
}
