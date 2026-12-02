<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Http\Requests\Concerns\ValidatesProjectReferences;

final class LinkDependencyRequest extends FormRequest
{
    use ValidatesProjectReferences;

    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'predecessor_node_id' => ['required', 'uuid', $this->projectNodeExists()],
            'successor_node_id' => ['required', 'uuid', 'different:predecessor_node_id', $this->projectNodeExists()],
            'dependency_type' => ['sometimes', Rule::enum(DependencyType::class)],
            'lag_days' => ['sometimes', 'integer', 'min:-365', 'max:365'],
        ];
    }
}
