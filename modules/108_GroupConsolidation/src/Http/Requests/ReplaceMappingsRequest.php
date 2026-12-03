<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GroupConsolidation\Domain\Enums\IcTag;

/**
 * Replaces the account mappings of a perimeter (local account to group account, intercompany tag, default counterparty).
 */
final class ReplaceMappingsRequest extends FormRequest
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
            'mappings' => ['present', 'array', 'max:5000'],
            'mappings.*.node_id' => ['nullable', 'uuid'],
            'mappings.*.source_account_code' => ['required', 'string', 'max:40'],
            'mappings.*.group_account_code' => ['required', 'string', 'max:20'],
            'mappings.*.ic_tag' => ['nullable', Rule::in(IcTag::values())],
            'mappings.*.counterparty_node_id' => ['nullable', 'uuid'],
        ];
    }
}
