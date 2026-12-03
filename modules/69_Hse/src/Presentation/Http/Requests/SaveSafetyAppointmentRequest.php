<?php

declare(strict_types=1);

namespace Modules\Hse\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Hse\Domain\Enums\SafetyAppointmentRole;

/**
 * Creates (POST) or updates (PUT) a safety appointment; the employee and the role are fixed after creation.
 */
final class SaveSafetyAppointmentRequest extends FormRequest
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
        $creating = $this->isMethod('POST');
        $required = $creating ? 'required' : 'sometimes';

        return [
            'employee_id' => [$creating ? 'required' : 'prohibited', 'uuid'],
            'role' => [$creating ? 'required' : 'prohibited', Rule::enum(SafetyAppointmentRole::class)],
            'valid_from' => [$required, 'date'],
            'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'],
            'appointing_document_reference' => ['nullable', 'string', 'max:191'],
            'document_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
