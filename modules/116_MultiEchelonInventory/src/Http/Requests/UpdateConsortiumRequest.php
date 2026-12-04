<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumAllocationMethod;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * Updates the agreement of a purchasing consortium (name, supplier, currency, allocation method, status).
 */
final class UpdateConsortiumRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'name' => ['sometimes', 'string', 'max:160'],
            'supplier_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('suppliers', 'id')->where(static fn ($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))],
            'currency' => ['sometimes', 'string', 'size:3'],
            'allocation_method' => ['sometimes', Rule::in(ConsortiumAllocationMethod::values())],
            'status' => ['sometimes', Rule::in(['ACTIVE', 'CLOSED'])],
            'notes' => ['sometimes', 'nullable', 'string', 'max:2000'],
        ];
    }
}
