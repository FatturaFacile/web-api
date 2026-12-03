<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Innolink milestone of a project.
 */
final class SaveMilestoneRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'code' => ['required', 'string', 'max:30'],
            'title' => ['required', 'string', 'max:160'],
            'due_date' => ['nullable', 'date'],
            'cash_budget' => ['nullable', 'numeric', 'min:0'],
            'in_kind_budget' => ['nullable', 'numeric', 'min:0'],
            'status' => ['nullable', Rule::in(['planned', 'in_progress', 'reached', 'approved'])],
        ];
    }
}
