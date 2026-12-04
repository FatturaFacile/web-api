<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Expense recovery debit note (nota di addebito spese insoluto) of a returned collection, kept as a draft until the invoicing engine issues it.
 *
 * @property string $customer_id
 * @property string|null $invoice_id
 * @property string $note_number
 * @property CarbonInterface $issue_date
 * @property string $currency
 * @property string $amount
 * @property string $status
 * @property string|null $description
 */
final class PenaltyDebitNote extends BaseEnterpriseModel
{
    protected $table = 'collection_penalty_debit_notes';

    protected function casts(): array
    {
        return ['issue_date' => 'date', 'amount' => 'decimal:2'];
    }
}
