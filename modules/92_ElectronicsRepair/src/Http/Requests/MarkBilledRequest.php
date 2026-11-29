<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Close the orders of a dealer and month after the cumulative invoice.
 */
final class MarkBilledRequest extends FormRequest
{
    use RepairRules;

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
            'dealer_id' => ['required', 'uuid', $this->inTenant('erepair_b2b_dealer_accounts')],
            'month' => ['required', 'date_format:Y-m'],
        ];
    }
}
