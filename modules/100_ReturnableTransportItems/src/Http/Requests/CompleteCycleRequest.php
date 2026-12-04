<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Close a cycle with its outcome and certificate. */
final class CompleteCycleRequest extends FormRequest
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
            'outcome' => ['required', Rule::in(['passed', 'failed_quarantined'])],
            'certificate_number' => ['nullable', 'string', 'max:80'],
            'performed_by' => ['nullable', 'string', 'max:160'],
            'completed_at' => ['nullable', 'date'],
            'next_inspection_valid_until' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
