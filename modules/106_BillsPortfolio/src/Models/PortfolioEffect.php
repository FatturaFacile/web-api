<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Enums\StampStatus;
use Modules\Treasury\Models\BankAccount;

/**
 * A cheque, pagherò, accepted draft or payable bill of the portfolio.
 *
 * @property string $protocol_number
 * @property EffectType $effect_type
 * @property EffectDirection $direction
 * @property EffectStatus $status
 * @property string $effect_number
 * @property CarbonInterface $issue_date
 * @property CarbonInterface $due_date
 * @property string $amount
 * @property string $currency
 * @property string|null $payment_place
 * @property string|null $domicile_bank_name
 * @property string|null $abi
 * @property string|null $cab
 * @property string|null $iban
 * @property string|null $swiss_iid
 * @property string|null $bic
 * @property string|null $customer_id
 * @property string|null $supplier_id
 * @property string|null $drawer_name
 * @property string|null $drawee_name
 * @property string|null $payee_name
 * @property string $stamp_rate_per_mille
 * @property string $stamp_duty_expected
 * @property string|null $stamp_duty_declared
 * @property StampStatus $stamp_duty_status
 * @property int $value_days
 * @property string|null $renewed_from_effect_id
 * @property string $renewal_interest_amount
 * @property string|null $current_list_id
 * @property string|null $endorsed_to_supplier_id
 * @property CarbonInterface|null $endorsed_at
 * @property string|null $bank_account_id
 * @property CarbonInterface|null $settled_at
 * @property string|null $registration_journal_entry_id
 * @property string|null $notes
 */
final class PortfolioEffect extends BaseEnterpriseModel
{
    protected $table = 'portfolio_effects';

    protected function casts(): array
    {
        return [
            'effect_type' => EffectType::class,
            'direction' => EffectDirection::class,
            'status' => EffectStatus::class,
            'stamp_duty_status' => StampStatus::class,
            'issue_date' => 'date',
            'due_date' => 'date',
            'endorsed_at' => 'date',
            'settled_at' => 'date',
            'amount' => 'decimal:2',
            'stamp_rate_per_mille' => 'decimal:3',
            'stamp_duty_expected' => 'decimal:2',
            'stamp_duty_declared' => 'decimal:2',
            'renewal_interest_amount' => 'decimal:2',
            'value_days' => 'integer',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'supplier_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function endorsedTo(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'endorsed_to_supplier_id');
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'bank_account_id');
    }

    /** @return BelongsTo<BillDiscountList, $this> */
    public function currentList(): BelongsTo
    {
        return $this->belongsTo(BillDiscountList::class, 'current_list_id');
    }

    /** @return BelongsTo<PortfolioEffect, $this> */
    public function renewedFrom(): BelongsTo
    {
        return $this->belongsTo(self::class, 'renewed_from_effect_id');
    }

    /** @return HasMany<PortfolioEffect, $this> */
    public function renewals(): HasMany
    {
        return $this->hasMany(self::class, 'renewed_from_effect_id');
    }

    /** @return HasMany<EffectAllocation, $this> */
    public function allocations(): HasMany
    {
        return $this->hasMany(EffectAllocation::class, 'portfolio_effect_id');
    }

    /** @return HasMany<EffectAttachment, $this> */
    public function attachments(): HasMany
    {
        return $this->hasMany(EffectAttachment::class, 'portfolio_effect_id');
    }

    /** @return HasMany<EffectLifecycleEvent, $this> */
    public function events(): HasMany
    {
        return $this->hasMany(EffectLifecycleEvent::class, 'portfolio_effect_id')->orderBy('occurred_at')->orderBy('created_at');
    }

    /** @return HasMany<ProtestDossier, $this> */
    public function dossiers(): HasMany
    {
        return $this->hasMany(ProtestDossier::class, 'portfolio_effect_id');
    }
}
