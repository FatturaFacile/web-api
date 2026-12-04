<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Inventory\Http\Requests\Concerns\ValidatesCarrierCredentials;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * Edits the connection settings of a carrier. The driver and the code never change; a credential left out (or sent
 * empty) keeps its stored value, so a secret does not have to travel back to the browser to be kept.
 */
final class UpdateShippingCarrierRequest extends FormRequest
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
        $carrier = ShippingCarrier::query()->find($this->route('id'));

        return [
            'name' => ['sometimes', 'required', 'string', 'max:150'],
            'contract_number' => ['nullable', 'string', 'max:100'],
            'tracking_url_template' => ['nullable', 'string', 'max:255'],
            'is_active' => ['sometimes', 'boolean'],
        ] + $this->credentialRules((string) $carrier?->driver);
    }

    /**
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
