<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\BillsPortfolio\Domain\Enums\DossierKind;
use Modules\BillsPortfolio\Domain\Enums\RecoveryStatus;

/**
 * Recall, unpaid or protest of an effect: the causal, the bank and notary protest fees (outlays, outside VAT, Art. 15 DPR 633/72), the default
 * interest and the amount charged back to the customer.
 *
 * @property string $case_number
 * @property string $portfolio_effect_id
 * @property string|null $customer_id
 * @property DossierKind $kind
 * @property string|null $reason_code
 * @property string|null $reason
 * @property CarbonInterface $event_date
 * @property string|null $notary_name
 * @property string $nominal_amount
 * @property string $bank_fees_amount
 * @property string $protest_fees_amount
 * @property string $default_interest_amount
 * @property string $total_recharged_amount
 * @property bool $fees_vat_exempt
 * @property bool $credit_block_applied
 * @property RecoveryStatus $recovery_status
 * @property string|null $journal_entry_id
 * @property list<string>|null $reopened_installment_ids
 * @property string|null $penalty_debit_note_id
 * @property string|null $previous_status
 * @property CarbonInterface|null $closed_at
 * @property string|null $notes
 */
final class ProtestDossier extends BaseEnterpriseModel
{
    protected $table = 'protest_dossiers';

    protected function casts(): array
    {
        return [
            'kind' => DossierKind::class,
            'recovery_status' => RecoveryStatus::class,
            'event_date' => 'date',
            'closed_at' => 'date',
            'nominal_amount' => 'decimal:2',
            'bank_fees_amount' => 'decimal:2',
            'protest_fees_amount' => 'decimal:2',
            'default_interest_amount' => 'decimal:2',
            'total_recharged_amount' => 'decimal:2',
            'fees_vat_exempt' => 'boolean',
            'credit_block_applied' => 'boolean',
            'reopened_installment_ids' => 'array',
        ];
    }

    /** @return BelongsTo<PortfolioEffect, $this> */
    public function effect(): BelongsTo
    {
        return $this->belongsTo(PortfolioEffect::class, 'portfolio_effect_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }
}
