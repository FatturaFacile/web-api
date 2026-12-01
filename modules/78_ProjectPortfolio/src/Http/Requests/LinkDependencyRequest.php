<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Enums\DependencyType;

final class LinkDependencyRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'predecessor_node_id' => ['required', 'uuid'],
            'successor_node_id' => ['required', 'uuid', 'different:predecessor_node_id'],
            'dependency_type' => ['sometimes', Rule::enum(DependencyType::class)],
            'lag_days' => ['sometimes', 'integer', 'min:-365', 'max:365'],
        ];
    }
}
