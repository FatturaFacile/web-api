<?php

declare(strict_types=1);

namespace Modules\Communication\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Communication\Services\TemplateRenderer;

/**
 * Validates the input of the live preview and of the letter PDF: a saved template or a text being typed, optionally an
 * invoice or quote to take the values from, and explicit variables (access is decided by module.access).
 */
final class PreviewTemplateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<int, callable(Validator): void>
     */
    public function after(): array
    {
        return [function (Validator $validator): void {
            $renderer = app(TemplateRenderer::class);

            foreach (['subject', 'body'] as $field) {
                if (is_string($this->input($field)) && $renderer->hasStrayBraces($this->input($field))) {
                    $validator->errors()->add($field, __('communication_errors.template.stray_braces'));
                }
            }
        }];
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'template_id' => ['nullable', 'uuid', Rule::exists('communication_templates', 'id')->where('tenant_id', $tenantId)],
            'subject' => ['nullable', 'string', 'max:255', 'regex:/^[^\r\n]*$/'],
            'body' => ['required_without:template_id', 'nullable', 'string', 'max:20000'],
            'document_type' => ['nullable', 'required_with:document_id', Rule::in(['invoice', 'quote'])],
            'document_id' => ['nullable', 'uuid'],
            'variables' => ['nullable', 'array', 'max:50'],
            'variables.*' => ['nullable', new ScalarText(1000)],
        ];
    }
}
