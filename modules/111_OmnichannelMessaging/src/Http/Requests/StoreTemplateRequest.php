<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OmnichannelMessaging\Http\Requests\Concerns\TemplateRules;

final class StoreTemplateRequest extends FormRequest
{
    use TemplateRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->templateRules(true);
        $rules['template_code'][] = Rule::unique('omni_message_templates', 'template_code')
            ->where('tenant_id', app(TenantContext::class)->getTenantId())
            ->where('account_id', $this->input('account_id'))
            ->where('locale_code', $this->input('locale_code'))
            ->whereNull('deleted_at');

        return $rules;
    }
}
