<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Create or change a geofence site. The code is unique inside the company.
 */
final class GeofenceSiteRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'name' => [$required, 'string', 'max:160'],
            'code' => [$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('attendance_geofence_sites', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'address' => ['nullable', 'string', 'max:255'],
            'country_code' => [$required, Rule::in(['CH', 'IT'])],
            'latitude' => [$required, 'numeric', 'between:-90,90'],
            'longitude' => [$required, 'numeric', 'between:-180,180'],
            'radius_meters' => ['nullable', 'integer', 'between:10,5000'],
            'allowed_wifi_ssids' => ['nullable', 'array', 'max:20'],
            'allowed_wifi_ssids.*' => ['string', 'max:64'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
