<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Illuminate\Validation\Rules\Unique;

/**
 * Shared validation building blocks of the private security requests: references and unique codes stay inside the active company.
 */
trait PrivateSecurityRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    protected function uniqueInTenant(string $table, string $column): Unique
    {
        $rule = Rule::unique($table, $column)->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
        $id = $this->route('id');

        return is_string($id) ? $rule->ignore($id) : $rule;
    }

    protected function contactInTenant(): Exists
    {
        return Rule::exists('contacts', 'id')->where('tenant_id', $this->tenantId());
    }

    /**
     * "required" when the request creates the record, "sometimes" when it changes it.
     */
    protected function requiredOnCreate(): string
    {
        return $this->isMethod('POST') ? 'required' : 'sometimes';
    }
}
