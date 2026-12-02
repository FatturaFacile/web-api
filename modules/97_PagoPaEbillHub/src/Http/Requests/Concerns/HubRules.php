<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Shared validation building blocks of the hub requests: every reference stays inside the active company.
 */
trait HubRules
{
    public function authorize(): bool
    {
        return true;
    }

    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId());
    }
}
