<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\ExpenseFuelType;

/**
 * An expense of a vehicle: fuel or charging, toll, maintenance, lease installment or insurance. Give two of net, VAT and gross (or the
 * gross alone for an amount without VAT, or only the invoice to take the totals from it).
 */
final class ExpenseRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $fuel = ExpenseCategory::FuelOrEvCharging->value;

        return $this->forMethod([
            'vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')],
            'transaction_date' => $this->filled('vendor_invoice_id') ? ['nullable', 'date_format:Y-m-d'] : ['required', 'date_format:Y-m-d'],
            'expense_category' => ['required', Rule::in(ExpenseCategory::values())],
            'fuel_type' => ['nullable', 'required_if:expense_category,'.$fuel, Rule::in(ExpenseFuelType::values())],
            'fuel_liters_or_kwh' => ['nullable', 'numeric', 'gt:0', 'max:9999999'],
            'odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'],
            'net_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'vat_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'gross_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'currency' => ['nullable', 'string', 'size:3'],
            'vendor_invoice_id' => ['nullable', 'uuid', $this->ownRow('passive_invoices')],
            'vendor' => ['nullable', 'string', 'max:160'],
            'external_reference' => ['nullable', 'string', 'max:190'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ]);
    }
}
