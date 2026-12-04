<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ProjectPortfolio\Http\Requests\Concerns\ProjectFieldRules;

final class InstantiateTemplateRequest extends FormRequest
{
    use ProjectFieldRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * Only what the new project may override: the rest comes from the template.
     *
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->projectFieldRules(partial: false);
        $rules['project_code'][0] = 'required';
        $rules['name'][0] = 'sometimes';
        $rules['project_type'][0] = 'sometimes';
        $rules['billing_model'][0] = 'sometimes';

        return $rules;
    }
}
