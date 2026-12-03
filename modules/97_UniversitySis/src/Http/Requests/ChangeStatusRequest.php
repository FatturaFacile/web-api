<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;

/**
 * Change the enrollment status of a career (suspension, withdrawal, repeating...).
 */
final class ChangeStatusRequest extends FormRequest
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
            'status' => ['required', Rule::enum(EnrollmentStatus::class)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
