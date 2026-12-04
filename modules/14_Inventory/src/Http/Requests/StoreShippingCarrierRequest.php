<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Http\Requests\Concerns\ValidatesCarrierCredentials;
use Modules\Inventory\Services\Shipping\ShippingManager;

final class StoreShippingCarrierRequest extends FormRequest
{
    use ValidatesCarrierCredentials;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'code' => ['required', 'string', 'max:50', Rule::unique('shipping_carriers', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())],
            'name' => ['required', 'string', 'max:150'],
            'driver' => ['required', 'string', Rule::in(ShippingManager::driverNames())],
            'contract_number' => ['nullable', 'string', 'max:100'],
            'tracking_url_template' => ['nullable', 'string', 'max:255'],
            'is_active' => ['sometimes', 'boolean'],
        ] + $this->credentialRules((string) $this->input('driver'));
    }

    /**
     * The nested rules only check the known keys: the credentials are stored as sent.
     *
     * @return array<string, mixed>
     */
    public function carrierData(): array
    {
        $data = $this->safe()->except('credentials');

        if ($this->has('credentials')) {
            $data['credentials'] = $this->input('credentials');
        }

        return $data;
    }
}
