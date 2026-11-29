<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\BoxStatus;
use Modules\EquineVertical\Domain\Enums\BoxZone;

/**
 * Create or change a stable box or paddock.
 */
final class SaveBoxRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'box_code' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'string', 'max:40'],
            'zone' => [$required, Rule::enum(BoxZone::class)],
            'status' => ['sometimes', Rule::enum(BoxStatus::class)],
            'capacity_note' => ['nullable', 'string', 'max:160'],
        ];
    }
}
