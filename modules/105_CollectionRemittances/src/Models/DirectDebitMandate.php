<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\MandateStatus;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\Treasury\Models\BankAccount;

/**
 * Direct debit mandate of a customer (SEPA SDD Core / B2B, SIX LSV+, PostFinance BDD).
 *
 * @property string $customer_id
 * @property string|null $company_bank_account_id
 * @property SchemeType $scheme_type
 * @property string $unique_mandate_reference
 * @property string $creditor_identifier
 * @property string $debtor_iban
 * @property string|null $debtor_bic
 * @property string $debtor_name
 * @property string|null $debtor_address
 * @property MandateSequenceType $sequence_type
 * @property MandateStatus $status
 * @property CarbonInterface|null $signed_at
 * @property string|null $signed_mandate_document_path
 * @property CarbonInterface|null $revoked_at
 * @property string|null $revocation_reason
 * @property CarbonInterface|null $last_collection_date
 * @property string|null $esr_qrr_reference_prefix
 * @property bool $bank_mandate_registered
 * @property bool $debtor_is_business
 * @property bool $ebill_direct_debit_active
 * @property string|null $ebill_transition_status
 */
final class DirectDebitMandate extends BaseEnterpriseModel
{
    protected $table = 'direct_debit_mandates';

    protected function casts(): array
    {
        return [
            'scheme_type' => SchemeType::class,
            'sequence_type' => MandateSequenceType::class,
            'status' => MandateStatus::class,
            'signed_at' => 'date',
            'revoked_at' => 'datetime',
            'last_collection_date' => 'date',
            'bank_mandate_registered' => 'boolean',
            'debtor_is_business' => 'boolean',
            'ebill_direct_debit_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'company_bank_account_id');
    }

    public function isCollectable(): bool
    {
        return $this->status === MandateStatus::ACTIVE && ! $this->ebill_direct_debit_active;
    }
}
