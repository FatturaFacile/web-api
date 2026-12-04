<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Manual driver bases of a pool for one period (machine hours, workshop square meters, custom percentage). */
final class ConfigureDriverWeightsRequest extends FormRequest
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
            'year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'month' => ['required', 'integer', 'min:1', 'max:12'],
            'bases' => ['present', 'array', 'max:2000'],
            'bases.*.project_id' => ['required', 'uuid', 'distinct', Rule::exists('projects', 'id')->where('tenant_id', $tenantId)],
            'bases.*.raw_base_value' => ['required', 'numeric', 'min:0', 'max:999999999999'],
        ];
    }
}
