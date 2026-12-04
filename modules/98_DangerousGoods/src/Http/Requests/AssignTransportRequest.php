<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Driver certificate and vehicle that carry a delivery note.
 */
final class AssignTransportRequest extends FormRequest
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
            'driver_certificate_id' => ['nullable', 'uuid', Rule::exists('adr_driver_certificates', 'id')->where('tenant_id', $tenantId)],
            'vehicle_profile_id' => ['nullable', 'uuid', Rule::exists('adr_vehicle_profiles', 'id')->where('tenant_id', $tenantId)],
        ];
    }
}
