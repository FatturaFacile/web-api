<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Formula\FormulaEvaluator;
use Modules\CustomFields\Domain\Formula\FormulaException;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * Evaluation of a formula against sample values, for the formula helper of the form builder.
 */
final class FormulaPreviewRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'entity_type' => ['required', Rule::in(CustomFieldEntity::values())],
            'expression' => ['required', 'string', 'max:'.FormulaEvaluator::MAX_LENGTH, function (string $attribute, mixed $value, \Closure $fail): void {
                try {
                    app(FormulaEvaluator::class)->assertValid((string) $value);
                } catch (FormulaException $exception) {
                    $fail(app(CustomFieldsDictionary::class)->error('formula_'.$exception->getMessage()));
                }
            }],
            'context' => ['nullable', 'array'],
        ];
    }
}
