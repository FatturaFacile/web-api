<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\TransferPricing\Domain\Enums\InvoiceLinkStatus;

/**
 * Mirrored invoice pair of a run and a recipient: the active invoice of the provider and the passive invoice of the recipient.
 *
 * @property string $run_id
 * @property string $agreement_id
 * @property string $recipient_tenant_id
 * @property string|null $active_invoice_id
 * @property string|null $active_invoice_number
 * @property string|null $passive_invoice_id
 * @property string|null $transaction_link_id
 * @property string|null $credit_note_id
 * @property InvoiceLinkStatus $status
 * @property string $net_amount
 * @property string $currency
 * @property string|null $error_message
 */
final class RunInvoice extends BaseEnterpriseModel
{
    protected $table = 'tp_run_invoices';

    protected function casts(): array
    {
        return ['status' => InvoiceLinkStatus::class, 'net_amount' => 'decimal:2'];
    }
}
