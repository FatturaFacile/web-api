<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Domain\Enums\ProjectStatus;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Create or change a subsidised project.
 */
final class SaveProjectRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'company_id' => ['nullable', 'uuid'],
            'code' => [$required, 'string', 'max:40'],
            'title' => [$required, 'string', 'max:255'],
            'project_type' => [$required, Rule::enum(ProjectType::class)],
            'cup_code' => ['nullable', 'string', 'max:15', 'regex:/^[A-Za-z0-9]{10,15}$/'],
            'granting_authority' => [$required, 'string', 'max:30'],
            'external_portal_ref' => ['nullable', 'string', 'max:80'],
            'statutory_clause_template' => ['nullable', 'string', 'max:2000'],
            'start_date' => ['nullable', 'date'],
            'end_date' => ['nullable', 'date', 'after_or_equal:start_date'],
            'currency' => ['nullable', 'string', Rule::in(['EUR', 'CHF'])],
            'total_approved_budget' => ['nullable', 'numeric', 'min:0'],
            'approved_grant_amount' => ['nullable', 'numeric', 'min:0'],
            'cash_contribution_budget' => ['nullable', 'numeric', 'min:0'],
            'in_kind_contribution_budget' => ['nullable', 'numeric', 'min:0'],
            'double_dipping_strict_lock' => ['nullable', 'boolean'],
            'project_manager_user_id' => ['nullable', 'uuid', Rule::exists('users', 'id')],
            'status' => ['sometimes', Rule::enum(ProjectStatus::class)],
        ];
    }
}
