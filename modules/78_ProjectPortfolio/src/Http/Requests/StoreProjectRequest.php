<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ProjectPortfolio\Http\Requests\Concerns\ProjectFieldRules;

final class StoreProjectRequest extends FormRequest
{
    use ProjectFieldRules;

    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            ...$this->projectFieldRules(partial: false),
            'is_template' => ['sometimes', 'boolean'],
            'template_name' => ['nullable', 'string', 'max:255'],
        ];
    }
}
