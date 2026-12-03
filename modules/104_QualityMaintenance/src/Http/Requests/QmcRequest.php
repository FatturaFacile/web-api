<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\QualityMaintenance\Services\QmcDictionary;

/**
 * Base of the requests of the quality-maintenance module: authorization is done by the module access middleware and the policy of the controller, the
 * validation keeps every referenced record inside the active company.
 */
abstract class QmcRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function tenantId(): ?string
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return $tenantId === null ? null : (string) $tenantId;
    }

    /** A record of the table (id) that belongs to the active company and is not deleted. */
    protected function ownRecord(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    protected function text(string $key): string
    {
        return app(QmcDictionary::class)->text(app(QmcDictionary::class)->requestLocale(), 'QMC.ERR.'.$key);
    }

    /** Whether the request creates a record (no record id in the route). */
    protected function isCreating(): bool
    {
        return $this->route('id') === null;
    }

    /**
     * "required" when the request creates the record, "sometimes" when it changes it.
     */
    protected function requiredWhenCreating(): string
    {
        return $this->isCreating() ? 'required' : 'sometimes';
    }
}
