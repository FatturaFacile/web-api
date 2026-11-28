<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\AiType;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Follicular ultrasound of a mare with the optional ovulation induction, insemination and pregnancy check (14 / 28 / 45 days).
 */
final class RecordExamRequest extends FormRequest
{
    use EquineRules;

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
            'examined_on' => ['required', 'date'],
            'left_ovary_follicle_mm' => ['nullable', 'numeric', 'between:0,120'],
            'right_ovary_follicle_mm' => ['nullable', 'numeric', 'between:0,120'],
            'uterine_edema_grade' => ['nullable', 'integer', 'between:0,'.config('equine_vertical.reproduction.uterine_edema_max')],
            'ovulation_induction_drug' => ['nullable', 'string', 'max:80'],
            'ovulation_induction_at' => ['nullable', 'date'],
            'inseminated' => ['nullable', 'boolean'],
            'ai_type' => ['nullable', 'required_if:inseminated,true', Rule::enum(AiType::class)],
            'straw_id' => ['nullable', 'uuid', $this->inTenant('equine_cryo_straws')],
            'insemination_at' => ['nullable', 'date'],
            'pregnancy_check' => ['nullable', 'array'],
            'pregnancy_check.day' => ['required_with:pregnancy_check', 'integer', 'in:'.implode(',', (array) config('equine_vertical.reproduction.pregnancy_check_days'))],
            'pregnancy_check.positive' => ['nullable', 'boolean'],
            'pregnancy_check.twins' => ['nullable', 'boolean'],
            'pregnancy_check.twin_reduction' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
