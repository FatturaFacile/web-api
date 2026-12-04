<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverSource;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverType;

/**
 * Create or change an allocation driver.
 */
final class SaveDriverRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'code' => [$required, 'string', 'max:40', Rule::unique('cost_allocation_drivers', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:160'],
            'unit_of_measure' => [$required, 'string', 'max:40'],
            'source_module' => ['nullable', Rule::enum(DriverSource::class)],
            'driver_type' => ['nullable', Rule::enum(DriverType::class)],
        ];
    }
}
