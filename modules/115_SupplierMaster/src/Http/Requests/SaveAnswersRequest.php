<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Answers of the qualification questionnaire; the value is whatever the question type expects (boolean, option value,
 * list of option values, number or file flag), validated by the scoring.
 */
final class SaveAnswersRequest extends FormRequest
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
            'answers' => ['required', 'array', 'min:1', 'max:200'],
            'answers.*.question_id' => ['required', 'uuid'],
            'answers.*.value' => ['nullable'],
            'answers.*.evidence_attachment_id' => ['nullable', 'uuid'],
        ];
    }
}
