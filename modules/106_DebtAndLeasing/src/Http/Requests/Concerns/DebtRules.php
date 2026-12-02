<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Tenant scoped rules shared by the debt and leasing requests.
 */
trait DebtRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId());
    }

    protected function creating(): bool
    {
        return $this->isMethod('POST');
    }

    protected function requiredWhenCreating(): string
    {
        return $this->creating() ? 'required' : 'sometimes';
    }
}
