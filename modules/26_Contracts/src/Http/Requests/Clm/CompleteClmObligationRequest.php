<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;

final class CompleteClmObligationRequest extends FormRequest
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
            'evidence_document_id' => ['nullable', 'uuid'],
            'completion_notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
