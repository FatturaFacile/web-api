<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\NotaryVertical\Domain\Enums\BillingDocumentKind;

/**
 * Quote (preventivo) or invoice (parcella) of a dossier; the invoice is the one of the invoicing engine (`invoice_id`).
 *
 * @property string $dossier_id
 * @property BillingDocumentKind $kind
 * @property string $channel
 * @property string|null $invoice_id
 * @property string $currency
 * @property string $anticipated_total
 * @property string $taxable_total
 * @property string $vat_total
 * @property string $withholding_total
 * @property string $gross_total
 * @property string $payable_total
 * @property list<array<string, mixed>>|null $lines
 */
final class BillingDocument extends BaseEnterpriseModel
{
    protected $table = 'notary_billing_documents';

    protected function casts(): array
    {
        return [
            'kind' => BillingDocumentKind::class,
            'lines' => 'array',
            'anticipated_total' => 'decimal:2',
            'taxable_total' => 'decimal:2',
            'vat_total' => 'decimal:2',
            'withholding_total' => 'decimal:2',
            'gross_total' => 'decimal:2',
            'payable_total' => 'decimal:2',
        ];
    }
}
