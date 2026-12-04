<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rules\Exists;
use Illuminate\Validation\Rule;

/**
 * Validation helpers of the workshop and tire shop requests: a referenced record must belong to the active company (a record of another company is
 * "does not exist", never leaked).
 */
trait WorkshopTireShopRules
{
    protected function inTenant(string $table, bool $softDeletes = true): Exists
    {
        $tenantId = (string) app(TenantContext::class)->getTenantId();

        return Rule::exists($table, 'id')->where(static function ($query) use ($tenantId, $softDeletes): void {
            $query->where('tenant_id', $tenantId);

            if ($softDeletes) {
                $query->whereNull('deleted_at');
            }
        });
    }

    /**
     * A record of the company or a global reference record (no company).
     */
    protected function inTenantOrGlobal(string $table): Exists
    {
        $tenantId = (string) app(TenantContext::class)->getTenantId();

        return Rule::exists($table, 'id')->where(static fn ($query) => $query->where(static fn ($inner) => $inner->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))->whereNull('deleted_at'));
    }
}
