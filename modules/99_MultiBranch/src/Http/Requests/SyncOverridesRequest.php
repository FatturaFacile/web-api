<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Replaces the item overrides of a geographic price list. */
final class SyncOverridesRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'overrides' => ['present', 'array', 'max:5000'],
            'overrides.*.product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'overrides.*.override_unit_price' => ['required', 'numeric', 'min:0'],
            'overrides.*.min_quantity' => ['nullable', 'numeric', 'gt:0'],
        ];
    }
}
