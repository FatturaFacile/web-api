<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests\Concerns;

use App\Rules\PublicHttpUrl;
use Illuminate\Validation\Rule;
use Modules\Inventory\Services\Shipping\ShippingManager;

/**
 * Rules of the `credentials` of a carrier, derived from what the driver declares it reads: any other key is refused,
 * so a tenant cannot smuggle settings (such as a proxy) into a driver, and every URL must be a public https address.
 */
trait ValidatesCarrierCredentials
{
    /**
     * @return array<string, mixed>
     */
    protected function credentialRules(string $driver): array
    {
        $keys = ShippingManager::credentialKeys($driver);
        $rules = ['credentials' => ['nullable', $keys === null ? 'array' : 'array:'.implode(',', $keys)]];

        foreach ($keys === null ? [] : ShippingManager::definitions() as $definition) {
            if ($definition['driver'] !== $driver) {
                continue;
            }

            foreach ($definition['fields'] as $field) {
                $rules['credentials.'.$field['key']] = match (true) {
                    $field['key'] === 'base_url' => ['nullable', 'string', 'max:255', new PublicHttpUrl(['https'], __('The carrier base URL must be a public https address.'))],
                    $field['key'] === 'service_code' => ['nullable', 'string', 'max:50', 'alpha_dash'],
                    $field['type'] === 'select' => ['nullable', 'string', Rule::in($field['options'] ?? [])],
                    default => ['nullable', 'string', 'max:255'],
                };
            }

            if ($definition['sender']) {
                $rules['credentials.sender'] = ['nullable', 'array:name,street,zip_code,city,country_code,phone,email'];
                $rules['credentials.sender.*'] = ['nullable', 'string', 'max:255'];
            }
        }

        return $rules;
    }
}
