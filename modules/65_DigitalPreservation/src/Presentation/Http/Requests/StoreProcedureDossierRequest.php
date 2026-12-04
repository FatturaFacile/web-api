<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class StoreProcedureDossierRequest extends FormRequest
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
            'title' => ['required', 'string', 'max:200'],
            'organisation_description' => ['required', 'string', 'max:20000'],
            'responsibilities' => ['required', 'string', 'max:20000'],
            'process_description' => ['required', 'string', 'max:20000'],
            'technical_description' => ['required', 'string', 'max:20000'],
            'security_measures' => ['required', 'string', 'max:20000'],
            'periodic_check_policy' => ['required', 'string', 'max:20000'],
            'valid_from' => ['required', 'date'],
        ];
    }
}
