<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Mapping of a distributor bill line to a customer.
 */
final class MapDistributorLineRequest extends FormRequest
{
    use MspRules;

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
            'customer_id' => ['required', 'uuid', $this->inTenant('contacts')],
            'cloud_subscription_id' => ['nullable', 'uuid', $this->inTenant('msp_cloud_subscriptions')],
        ];
    }
}
