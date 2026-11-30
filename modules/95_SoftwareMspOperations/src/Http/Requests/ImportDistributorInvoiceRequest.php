<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Domain\Enums\CloudVendor;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * A distributor bill with its lines.
 */
final class ImportDistributorInvoiceRequest extends FormRequest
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
            'vendor' => ['required', Rule::enum(CloudVendor::class)],
            'distributor_name' => ['nullable', 'string', 'max:160'],
            'invoice_number' => ['required', 'string', 'max:80'],
            'period_start' => ['required', 'date'],
            'period_end' => ['required', 'date', 'after_or_equal:period_start'],
            'currency' => ['nullable', 'string', Rule::in(['EUR', 'CHF'])],
            'lines' => ['required', 'array', 'min:1', 'max:2000'],
            'lines.*.customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'lines.*.customer_ref' => ['nullable', 'string', 'max:160'],
            'lines.*.sku' => ['required', 'string', 'max:120'],
            'lines.*.description' => ['nullable', 'string', 'max:300'],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0', 'max:1000000'],
            'lines.*.unit_cost' => ['required', 'numeric', 'min:0', 'max:10000000'],
        ];
    }
}
