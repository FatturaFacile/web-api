<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;

/**
 * Add or change an edge of the prerequisite matrix.
 */
final class SavePrerequisiteRequest extends FormRequest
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
            'course_module_id' => ['required', 'uuid'],
            'prerequisite_course_module_id' => ['required', 'uuid', 'different:course_module_id'],
            'rule_type' => ['sometimes', Rule::enum(PrerequisiteRule::class)],
        ];
    }
}
