<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ProjectPortfolio\Http\Requests\Concerns\ProjectFieldRules;

final class UpdateProjectRequest extends FormRequest
{
    use ProjectFieldRules;

    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            ...$this->projectFieldRules(partial: true, ignoreProjectId: $this->routeProjectId()),
            'is_template' => ['sometimes', 'boolean'],
            'template_name' => ['nullable', 'string', 'max:255'],
            'planned_hours' => ['sometimes', 'numeric', 'min:0'],
            'actual_hours' => ['sometimes', 'numeric', 'min:0'],
            'planned_cost' => ['sometimes', 'numeric', 'min:0'],
            'actual_cost' => ['sometimes', 'numeric', 'min:0'],
            'planned_revenue' => ['sometimes', 'numeric', 'min:0'],
            'percent_complete' => ['sometimes', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
