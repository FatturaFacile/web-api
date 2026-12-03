<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MasterProductionSchedule\Domain\Enums\MpsCellField;

/**
 * Inline edit of one cell of the MPS matrix.
 */
final class UpdateMpsCellRequest extends FormRequest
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
            'field' => ['required', Rule::enum(MpsCellField::class)],
            'value' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'locked' => ['sometimes', 'boolean'],
            'management_override' => ['sometimes', 'boolean'],
            'note' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
