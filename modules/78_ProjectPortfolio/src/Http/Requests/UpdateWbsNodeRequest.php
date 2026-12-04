<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Http\Requests\Concerns\WbsNodeRules;
use Modules\ProjectPortfolio\Models\WbsNode;

final class UpdateWbsNodeRequest extends FormRequest
{
    use WbsNodeRules;

    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        $rules = $this->wbsNodeRules(partial: true);
        $node = $this->route('node');

        // A node cannot be its own parent.
        $rules['parent_node_id'][] = Rule::notIn([$node instanceof WbsNode ? (string) $node->id : (string) $node]);

        return $rules;
    }
}
