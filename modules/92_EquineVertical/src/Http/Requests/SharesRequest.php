<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Replace the syndicate shares of a horse (the total is checked by the domain: exactly 100.0000 %).
 */
final class SharesRequest extends FormRequest
{
    use EquineRules;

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
            'shares' => ['required', 'array', 'min:1', 'max:50'],
            'shares.*.owner_customer_id' => ['required', 'uuid', $this->inTenant('contacts')],
            'shares.*.ownership_percentage' => ['required', 'numeric', 'gt:0', 'max:100'],
            'shares.*.is_syndicate_manager' => ['nullable', 'boolean'],
            'shares.*.valid_from' => ['nullable', 'date'],
            'shares.*.valid_to' => ['nullable', 'date', 'after_or_equal:shares.*.valid_from'],
        ];
    }
}
