<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Existence rules limited to the active company: a record of another company is as good as missing.
 */
trait ScopesFiscalRules
{
    protected function existsInTenant(string $table, bool $softDeletes = true): Exists
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return Rule::exists($table, 'id')->where(static function ($query) use ($tenantId, $softDeletes): void {
            $query->where('tenant_id', $tenantId);

            if ($softDeletes) {
                $query->whereNull('deleted_at');
            }
        });
    }
}
