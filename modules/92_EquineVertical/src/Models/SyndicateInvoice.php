<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\EquineVertical\Domain\Enums\InvoiceChannel;

/**
 * Invoice generated for one co-owner of a syndicate batch.
 *
 * @property string $batch_id
 * @property string $owner_customer_id
 * @property string|null $invoice_id
 * @property InvoiceChannel $channel
 * @property bool $health_expense_flag
 * @property string $share_percentage
 * @property string $net
 * @property string $vat
 * @property string $gross
 */
final class SyndicateInvoice extends BaseEnterpriseModel
{
    protected $table = 'equine_syndicate_invoices';

    protected function casts(): array
    {
        return [
            'channel' => InvoiceChannel::class,
            'health_expense_flag' => 'boolean',
            'share_percentage' => 'decimal:4',
            'net' => 'decimal:2',
            'vat' => 'decimal:2',
            'gross' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function owner(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'owner_customer_id');
    }

    /**
     * @return BelongsTo<InvoiceBatch, $this>
     */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(InvoiceBatch::class, 'batch_id');
    }
}
