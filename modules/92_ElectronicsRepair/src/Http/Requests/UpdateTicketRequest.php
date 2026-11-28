<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Change the quote, promised time, tray or dealer of an open ticket.
 */
final class UpdateTicketRequest extends FormRequest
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
            'quoted_amount' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'promised_minutes' => ['nullable', 'integer', 'between:'.config('erepair.express_minutes.min').','.config('erepair.express_minutes.max')],
            'esd_tray_number' => ['nullable', 'string', 'max:20'],
            'problem_description' => ['nullable', 'string', 'max:2000'],
            'b2b_dealer_account_id' => ['nullable', 'uuid', $this->inTenant('erepair_b2b_dealer_accounts')],
        ];
    }
}
