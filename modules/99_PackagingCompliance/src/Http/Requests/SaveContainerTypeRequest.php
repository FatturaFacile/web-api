<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PackagingCompliance\Domain\Enums\ContainerKind;

/**
 * A returnable container type of the master (code unique inside the company).
 */
final class SaveContainerTypeRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        if (is_string($this->input('code'))) {
            $this->merge(['code' => strtoupper(trim($this->input('code')))]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();
        $ignore = $this->route('id');

        return [
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('returnable_container_types', 'code')->where('tenant_id', $tenantId)->ignore($ignore)],
            'container_type' => ['required', Rule::enum(ContainerKind::class)],
            'name' => ['required', 'string', 'max:160'],
            'product_id' => ['nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'deposit_unit_value' => ['required', 'numeric', 'min:0', 'max:1000000'],
            'currency' => ['required', 'string', Rule::in(['EUR', 'CHF'])],
            'max_return_days' => ['required', 'integer', 'min:1', 'max:3650'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
