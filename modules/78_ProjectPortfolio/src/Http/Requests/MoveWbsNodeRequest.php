<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Http\Requests\Concerns\ValidatesProjectReferences;
use Modules\ProjectPortfolio\Models\WbsNode;

final class MoveWbsNodeRequest extends FormRequest
{
    use ValidatesProjectReferences;

    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        $node = $this->route('node');

        return [
            'parent_node_id' => [
                'nullable',
                'uuid',
                $this->projectNodeExists(),
                Rule::notIn([$node instanceof WbsNode ? (string) $node->id : (string) $node]),
            ],
            'sort_order' => ['sometimes', 'integer', 'min:0'],
        ];
    }
}
