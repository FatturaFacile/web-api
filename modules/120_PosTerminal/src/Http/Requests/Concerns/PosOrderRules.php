<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests\Concerns;

use Illuminate\Validation\Rule;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Enums\TenderType;

/**
 * Validation of an order input, shared by completion, parking and the offline batch (where every rule lives under `orders.*`).
 */
trait PosOrderRules
{
    /**
     * @return array<string, array<int, mixed>>
     */
    protected function orderRules(string $prefix = '', bool $paymentsRequired = true): array
    {
        $rules = [
            'client_offline_uuid' => ['required', 'uuid'],
            'pos_session_id' => ['required', 'uuid'],
            'customer_id' => ['nullable', 'uuid'],
            'new_customer' => ['nullable', 'array'],
            'new_customer.company_name' => ['nullable', 'string', 'max:160'],
            'new_customer.first_name' => ['nullable', 'string', 'max:80'],
            'new_customer.last_name' => ['nullable', 'string', 'max:80'],
            'new_customer.vat_number' => ['nullable', 'string', 'max:30'],
            'new_customer.fiscal_code' => ['nullable', 'string', 'max:20'],
            'new_customer.sdi_code' => ['nullable', 'string', 'max:7'],
            'new_customer.pec' => ['nullable', 'email', 'max:160'],
            'new_customer.uid_number' => ['nullable', 'string', 'max:30'],
            'new_customer.email' => ['nullable', 'email', 'max:160'],
            'new_customer.country' => ['nullable', 'string', 'size:2'],
            'new_customer.address' => ['nullable', 'array'],
            'new_customer.address.street' => ['nullable', 'string', 'max:160'],
            'new_customer.address.house_number' => ['nullable', 'string', 'max:20'],
            'new_customer.address.postal_code' => ['nullable', 'string', 'max:20'],
            'new_customer.address.city' => ['nullable', 'string', 'max:120'],
            'new_customer.address.state_canton' => ['nullable', 'string', 'max:60'],
            'new_customer.address.country' => ['nullable', 'string', 'size:2'],
            'price_list_id' => ['nullable', 'uuid'],
            'document_type' => ['nullable', Rule::in(DocumentType::values())],
            'issued_at' => ['nullable', 'date'],
            'note' => ['nullable', 'string', 'max:500'],
            'table_label' => ['nullable', 'string', 'max:80'],
            'lines' => ['required', 'array', 'min:1', 'max:500'],
            'lines.*.product_id' => ['required', 'uuid'],
            'lines.*.variant_id' => ['nullable', 'uuid'],
            'lines.*.lot_or_serial_id' => ['nullable', 'uuid'],
            'lines.*.description' => ['nullable', 'string', 'max:255'],
            'lines.*.barcode_scanned' => ['nullable', 'string', 'max:64'],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0', 'max:999999'],
            'lines.*.unit_price_net' => ['nullable', 'numeric', 'min:0'],
            'lines.*.discount_percent' => ['nullable', 'numeric', 'between:0,100'],
            'lines.*.vat_rate_id' => ['nullable', 'uuid'],
            'payments' => [$paymentsRequired ? 'required' : 'nullable', 'array', 'max:12'],
            'payments.*.tender_type' => ['required', Rule::in(TenderType::values())],
            'payments.*.amount' => ['required', 'numeric', 'min:0'],
            'payments.*.cash_tendered' => ['nullable', 'numeric', 'min:0'],
            'payments.*.terminal_transaction_ref' => ['nullable', 'string', 'max:80'],
            'payments.*.gift_card_code' => ['nullable', 'string', 'max:64', 'required_if:payments.*.tender_type,gift_card'],
            'payments.*.loyalty_points_redeemed' => ['nullable', 'numeric', 'min:0'],
        ];

        if ($prefix === '') {
            return $rules;
        }

        $prefixed = [];

        foreach ($rules as $key => $rule) {
            $prefixed[$prefix.$key] = array_map(
                static fn (mixed $item): mixed => is_string($item) ? str_replace('payments.*.tender_type', $prefix.'payments.*.tender_type', $item) : $item,
                $rule,
            );
        }

        return $prefixed;
    }
}
