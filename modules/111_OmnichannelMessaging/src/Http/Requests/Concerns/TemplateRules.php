<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Validation\Rule;
use Modules\OmnichannelMessaging\Application\Services\DefaultTemplateProvisioner;
use Modules\OmnichannelMessaging\Application\Services\TemplateRenderer;
use Modules\OmnichannelMessaging\Domain\Enums\ApprovalStatus;
use Modules\OmnichannelMessaging\Domain\Enums\HeaderMediaType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;

/**
 * The fields of a message template, shared by the create and update requests. Placeholders must run {{1}} to {{n}} without gaps (the Meta rule) and a
 * template carries at most three quick replies.
 */
trait TemplateRules
{
    /**
     * @return array<string, mixed>
     */
    protected function templateRules(bool $creating, ?string $ignoreId = null): array
    {
        $required = $creating ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'account_id' => [$required, 'uuid', Rule::exists('omni_messaging_accounts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'template_code' => [$required, 'string', 'max:80', 'regex:/^[a-z0-9][a-z0-9_]*$/'],
            'external_template_name' => ['nullable', 'string', 'max:120', 'regex:/^[a-z0-9_]+$/'],
            'category' => [$required, 'string', Rule::in(MessageCategory::values())],
            'locale_code' => [$required, 'string', Rule::in(DefaultTemplateProvisioner::Locales)],
            'header_media_type' => ['sometimes', 'string', Rule::in(HeaderMediaType::values())],
            'body_text' => [$required, 'string', 'min:1', 'max:1024'],
            'body_placeholders_schema' => ['sometimes', 'nullable', 'array', 'max:20'],
            'body_placeholders_schema.*.index' => ['required', 'integer', 'min:1', 'max:20'],
            'body_placeholders_schema.*.key' => ['required', 'string', 'max:60'],
            'body_placeholders_schema.*.label' => ['nullable', 'string', 'max:120'],
            'body_placeholders_schema.*.source' => ['nullable', 'string', 'max:120'],
            'interactive_buttons' => ['sometimes', 'nullable', 'array', 'max:3'],
            'interactive_buttons.*.id' => ['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9_]+$/'],
            'interactive_buttons.*.type' => ['required', 'string', Rule::in(['quick_reply', 'url'])],
            'interactive_buttons.*.label' => ['required', 'string', 'max:25'],
            'interactive_buttons.*.url' => ['nullable', 'string', 'url', 'max:500'],
            'approval_status' => ['sometimes', 'string', Rule::in(ApprovalStatus::values())],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }

    public function withValidator(Validator $validator): void
    {
        $validator->after(function (Validator $validator): void {
            $body = $this->input('body_text');

            if (! is_string($body)) {
                return;
            }

            $numbers = app(TemplateRenderer::class)->placeholders($body);

            if ($numbers !== [] && $numbers !== range(1, count($numbers))) {
                $validator->errors()->add('body_text', __('omnichannel_errors.placeholders_not_sequential'));
            }
        });
    }
}
