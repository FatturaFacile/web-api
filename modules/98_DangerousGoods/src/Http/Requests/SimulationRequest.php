<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Real-time ADR simulation of an order or delivery note draft, or of a multi-drop tour (the lines of all its stops).
 */
final class SimulationRequest extends FormRequest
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
        $own = static fn (string $table) => Rule::exists($table, 'id')->where('tenant_id', $tenantId);

        return [
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.product_id' => ['required', 'uuid', $own('products')],
            'items.*.quantity' => ['required', 'numeric', 'min:0', 'max:100000000'],
            'items.*.unit' => ['nullable', 'string', 'max:10'],
            'items.*.description' => ['nullable', 'string', 'max:255'],
            'driver_certificate_id' => ['nullable', 'uuid', $own('adr_driver_certificates')],
            'vehicle_profile_id' => ['nullable', 'uuid', $own('adr_vehicle_profiles')],
            'date' => ['nullable', 'date'],
            'language' => ['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))],
        ];
    }
}
