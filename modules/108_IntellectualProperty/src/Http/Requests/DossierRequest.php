<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Generate the Patent Box documentation dossier and optionally seal it with the time stamp in one step.
 */
final class DossierRequest extends FormRequest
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
        return ['seal' => ['nullable', 'boolean']];
    }
}
