<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\GoverningLaw;

final class SaveClmClauseTemplateRequest extends FormRequest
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
        $isUpdate = $this->isMethod('PUT') || $this->isMethod('PATCH');

        return [
            'code' => [$isUpdate ? 'sometimes' : 'required', 'string', 'max:64'],
            'category' => [$isUpdate ? 'sometimes' : 'required', 'string', Rule::in(ClauseCategory::values())],
            'title' => [$isUpdate ? 'sometimes' : 'required', 'string', 'max:255'],
            'title_translations' => ['nullable', 'array'],
            'title_translations.it' => ['nullable', 'string', 'max:255'],
            'title_translations.en' => ['nullable', 'string', 'max:255'],
            'title_translations.de' => ['nullable', 'string', 'max:255'],
            'title_translations.fr' => ['nullable', 'string', 'max:255'],
            'body' => [$isUpdate ? 'sometimes' : 'required', 'string'],
            'body_translations' => ['nullable', 'array'],
            'body_translations.it' => ['nullable', 'string'],
            'body_translations.en' => ['nullable', 'string'],
            'body_translations.de' => ['nullable', 'string'],
            'body_translations.fr' => ['nullable', 'string'],
            'is_onerous_art_1341' => ['sometimes', 'boolean'],
            'governing_law' => ['sometimes', 'string', Rule::in(GoverningLaw::values())],
            'is_active' => ['sometimes', 'boolean'],
            'sort_order' => ['sometimes', 'integer', 'min:0', 'max:65535'],
        ];
    }
}
