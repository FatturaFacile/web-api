<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rules\Exists;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Base of the form requests of the module: writing needs the `manage` ability; tenant-scoped `exists` rules.
 */
abstract class SolarOmRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('manage', PlantTwin::class);
    }

    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function existsInTenant(string $table): Exists
    {
        return (new Exists($table, 'id'))->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }
}
