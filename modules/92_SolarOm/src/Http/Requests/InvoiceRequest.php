<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\BillingSource;
use Modules\SolarOm\Models\PlantTwin;

/**
 * One-click billing (FatturaPA / Swiss QR-bill through the invoicing module): reserved to the `bill` ability.
 */
final class InvoiceRequest extends SolarOmRequest
{
    public function authorize(): bool
    {
        return Gate::allows('bill', PlantTwin::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'source' => ['required', Rule::enum(BillingSource::class)],
            'contact_id' => ['nullable', 'uuid', $this->existsInTenant('contacts')],
            'source_id' => ['nullable', 'uuid'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'months' => ['nullable', 'integer', 'between:1,12'],
            'amount' => ['nullable', 'numeric', 'min:0.01', 'max:99999999'],
        ];
    }
}
