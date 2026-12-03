<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;

/**
 * Create or change a reply template of the company (system templates are read-only).
 */
final class SaveTemplateRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'code' => [$required, 'string', 'max:60', 'regex:/^[a-z0-9_]+$/', Rule::unique('certified_reply_templates', 'code')->where('tenant_id', $tenantId)->where('locale', $this->input('locale'))->whereNull('deleted_at')->ignore($this->route('id'))],
            'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)],
            'locale' => [$required, Rule::in(['it', 'de', 'fr', 'en'])],
            'name' => [$required, 'string', 'max:190'],
            'subject_template' => [$required, 'string', 'max:255'],
            'body_template' => [$required, 'string', 'max:20000'],
            'applicable_categories' => ['nullable', 'array'],
            'applicable_categories.*' => [Rule::enum(ActCategory::class)],
            'is_active' => ['boolean'],
        ];
    }
}
