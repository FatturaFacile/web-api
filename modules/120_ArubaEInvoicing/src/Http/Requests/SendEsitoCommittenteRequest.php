<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class SendEsitoCommittenteRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'esito' => ['required', Rule::in(['EC01', 'EC02'])],
            'description' => ['nullable', 'string', 'max:255', 'required_if:esito,EC02'],
        ];
    }
}
