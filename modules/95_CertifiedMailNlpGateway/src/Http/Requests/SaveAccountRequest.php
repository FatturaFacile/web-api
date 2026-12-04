<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use App\Rules\PublicHost;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;

/**
 * Create or change a certified mailbox. Mail servers must be public hosts (the server connects to them on behalf of the company).
 */
final class SaveAccountRequest extends FormRequest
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
        $creating = $this->isMethod('POST');
        $required = $creating ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'name' => [$required, 'string', 'max:120'],
            'provider_type' => [$creating ? 'required_without:preset' : 'sometimes', Rule::enum(ProviderType::class)],
            'preset' => ['nullable', 'string', Rule::in(array_keys((array) config('certified_mail.presets', [])))],
            'address' => [$required, 'email', 'max:190', Rule::unique('certified_mail_accounts', 'address')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'imap_host' => ['nullable', 'string', 'max:190', new PublicHost],
            'imap_port' => ['nullable', 'integer', 'between:1,65535'],
            'imap_encryption' => ['nullable', Rule::in(['ssl', 'tls'])],
            'smtp_host' => ['nullable', 'string', 'max:190', new PublicHost],
            'smtp_port' => ['nullable', 'integer', 'between:1,65535'],
            'smtp_encryption' => ['nullable', Rule::in(['ssl', 'tls'])],
            'username' => ['nullable', 'string', 'max:190'],
            'password' => ['nullable', 'string', 'max:500'],
            'api_base_url' => ['nullable', 'url:https', 'max:255'],
            'api_key' => ['nullable', 'string', 'max:2000'],
            'organization_certificate' => ['nullable', 'string', 'max:20000'],
            'compliance_flags' => ['nullable', 'array'],
            'compliance_flags.zertes' => ['boolean'],
            'compliance_flags.oel_lp' => ['boolean'],
            'compliance_flags.schkg' => ['boolean'],
            'compliance_flags.lp' => ['boolean'],
            'polling_interval_minutes' => ['nullable', 'integer', 'between:5,1440'],
            'default_assignee_user_id' => ['nullable', 'uuid', Rule::exists('users', 'id')],
            'default_assignee_role' => ['nullable', 'string', 'max:40'],
            'auto_archive' => ['boolean'],
            'is_active' => ['boolean'],
        ];
    }
}
