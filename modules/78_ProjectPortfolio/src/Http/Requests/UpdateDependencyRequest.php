<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Enums\DependencyType;

final class UpdateDependencyRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'dependency_type' => ['sometimes', Rule::enum(DependencyType::class)],
            'lag_days' => ['sometimes', 'integer', 'min:-365', 'max:365'],
        ];
    }
}
