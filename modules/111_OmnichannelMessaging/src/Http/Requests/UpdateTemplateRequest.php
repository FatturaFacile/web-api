<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OmnichannelMessaging\Http\Requests\Concerns\TemplateRules;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;

final class UpdateTemplateRequest extends FormRequest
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
        $rules = $this->templateRules(false);
        // The account of a template never changes; code and language only within the uniqueness of the account.
        unset($rules['account_id']);
        $rules['template_code'][] = Rule::unique('omni_message_templates', 'template_code')
            ->ignore((string) $this->route('id'))
            ->where('tenant_id', app(TenantContext::class)->getTenantId())
            ->where('account_id', $this->input('account_id', $this->accountOfRoute()))
            ->where('locale_code', $this->input('locale_code'))
            ->whereNull('deleted_at');

        return $rules;
    }

    private function accountOfRoute(): ?string
    {
        return ApprovedMessageTemplate::query()->whereKey((string) $this->route('id'))->value('account_id');
    }
}
