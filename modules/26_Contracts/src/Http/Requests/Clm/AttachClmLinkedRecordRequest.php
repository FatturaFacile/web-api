<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Contracts\Domain\Enums\LinkedModuleCode;

final class AttachClmLinkedRecordRequest extends FormRequest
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
            'module_code' => ['required', 'string', Rule::in(LinkedModuleCode::values())],
            'linked_entity_id' => ['required', 'uuid'],
            'sync_indexation' => ['sometimes', 'boolean'],
        ];
    }
}
