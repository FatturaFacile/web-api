<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumAllocationMethod;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * Creates a purchasing consortium (the requesting company becomes its coordinator).
 */
final class StoreConsortiumRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/'],
            'name' => ['required', 'string', 'max:160'],
            'supplier_id' => ['nullable', 'uuid', Rule::exists('suppliers', 'id')->where(static fn ($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))],
            'currency' => ['nullable', 'string', 'size:3'],
            'allocation_method' => ['nullable', Rule::in(ConsortiumAllocationMethod::values())],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
