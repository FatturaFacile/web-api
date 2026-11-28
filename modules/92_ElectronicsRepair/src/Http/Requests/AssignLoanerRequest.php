<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Lend a courtesy device to a ticket.
 */
final class AssignLoanerRequest extends FormRequest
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
            'loaner_device_id' => ['required', 'uuid', $this->inTenant('erepair_loaner_devices')],
        ];
    }
}
