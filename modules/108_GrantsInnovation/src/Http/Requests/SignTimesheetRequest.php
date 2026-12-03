<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Digital signature of a timesheet (researcher or technical / project manager).
 */
final class SignTimesheetRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'role' => ['required', Rule::in(['researcher', 'pm'])],
        ];
    }
}
