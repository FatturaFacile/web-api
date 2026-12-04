<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class PreviewTemplateRequest extends FormRequest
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
            'template_id' => ['nullable', 'uuid', 'required_without:body_text'],
            'body_text' => ['nullable', 'string', 'max:1024', 'required_without:template_id'],
            'interactive_buttons' => ['sometimes', 'nullable', 'array', 'max:3'],
            'interactive_buttons.*.id' => ['required', 'string', 'max:64'],
            'interactive_buttons.*.type' => ['required', 'string', Rule::in(['quick_reply', 'url'])],
            'interactive_buttons.*.label' => ['required', 'string', 'max:25'],
            'interactive_buttons.*.url' => ['nullable', 'string', 'max:500'],
            'variables' => ['sometimes', 'nullable', 'array'],
            'variables.*' => ['nullable', 'string', 'max:300'],
        ];
    }
}
