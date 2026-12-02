<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * The postal print and dispatch queue (Mod 190) of the invoices the eBill could not reach: the PDF with the embedded QR-bill slip waits here for the print run.
 *
 * @property string|null $invoice_id
 * @property string|null $customer_id
 * @property string|null $biller_profile_id
 * @property string|null $transmission_id
 * @property string $status
 * @property string|null $pdf_path
 * @property array<string, mixed>|null $recipient_address
 * @property Carbon|null $queued_at
 * @property Carbon|null $sent_at
 */
final class EbillPostalDispatch extends BaseEnterpriseModel
{
    protected $table = 'ebill_postal_dispatches';

    protected function casts(): array
    {
        return ['recipient_address' => 'array', 'queued_at' => 'datetime', 'sent_at' => 'datetime'];
    }
}
