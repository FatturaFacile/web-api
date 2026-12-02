<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * An order received through the NSO (Nodo Smistamento Ordini) from a healthcare entity of the SSN, with the identification triplet that follows it into the
 * invoice, its match to the internal customer and sales order, and the answers of the supplier.
 *
 * @property string|null $contact_id
 * @property string|null $sales_order_id
 * @property string|null $invoice_id
 * @property string|null $related_order_id
 * @property string $document_kind
 * @property string $cycle
 * @property string $status
 * @property string $match_status
 * @property string $order_id
 * @property CarbonInterface $issue_date
 * @property CarbonInterface|null $requested_delivery_date
 * @property string|null $delivery_name
 * @property string|null $buyer_endpoint_id
 * @property string|null $supplier_endpoint_id
 * @property string|null $agreement_code
 * @property string|null $triplet
 * @property string|null $cig
 * @property string|null $cup
 * @property string|null $buyer_name
 * @property string|null $buyer_vat
 * @property string|null $buyer_fiscal_code
 * @property string|null $buyer_ipa_code
 * @property string $currency
 * @property string $total_net
 * @property string $total_gross
 * @property string $received_via
 * @property string|null $response_code
 * @property string|null $response_note
 * @property CarbonInterface|null $responded_at
 * @property string|null $xml_content
 * @property string|null $response_xml
 * @property list<string>|null $unmatched_reasons
 */
final class NsoOrder extends BaseEnterpriseModel
{
    protected $table = 'nso_orders';

    protected function casts(): array
    {
        return [
            'issue_date' => 'date',
            'requested_delivery_date' => 'date',
            'total_net' => 'decimal:2',
            'total_gross' => 'decimal:2',
            'responded_at' => 'datetime',
            'unmatched_reasons' => 'array',
        ];
    }

    /** @return HasMany<NsoOrderLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(NsoOrderLine::class, 'nso_order_id')->orderBy('position');
    }

    /** @return HasMany<NsoOrderEvent, $this> */
    public function events(): HasMany
    {
        return $this->hasMany(NsoOrderEvent::class, 'nso_order_id')->orderBy('created_at');
    }
}
