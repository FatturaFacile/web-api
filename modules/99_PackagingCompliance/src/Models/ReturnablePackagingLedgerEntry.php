<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * One movement of the returnable packaging ledger (vuoti a rendere / Leergut) of a partner.
 *
 * @property string $partner_id
 * @property string $partner_role
 * @property string $document_type
 * @property string|null $document_id
 * @property Carbon $document_date
 * @property Carbon|null $due_return_date
 * @property string $container_type_id
 * @property string $container_type
 * @property string $movement_type
 * @property string $delivered_qty
 * @property string $returned_qty
 * @property string $billed_qty
 * @property string $open_unreturned_qty
 * @property string $balance_at_partner
 * @property string $deposit_unit_value
 * @property string $deposit_total_amount
 * @property string $currency
 * @property string|null $vat_exempt_regime
 * @property string $billing_status
 * @property string|null $billed_invoice_id
 * @property string|null $deposit_invoice_id
 * @property string|null $notes
 */
final class ReturnablePackagingLedgerEntry extends BaseEnterpriseModel
{
    protected $table = 'returnable_packaging_ledger';

    protected function casts(): array
    {
        return [
            'document_date' => 'date',
            'due_return_date' => 'date',
            'delivered_qty' => 'decimal:4',
            'returned_qty' => 'decimal:4',
            'billed_qty' => 'decimal:4',
            'open_unreturned_qty' => 'decimal:4',
            'balance_at_partner' => 'decimal:4',
            'deposit_unit_value' => 'decimal:4',
            'deposit_total_amount' => 'decimal:4',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function partner(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'partner_id');
    }

    /** @return BelongsTo<ReturnableContainerType, $this> */
    public function containerTypeModel(): BelongsTo
    {
        return $this->belongsTo(ReturnableContainerType::class, 'container_type_id');
    }
}
