<?php

declare(strict_types=1);

namespace Modules\GeneralLedger\Models;

use App\Domain\Audit\Concerns\HasImmutableAuditTrail;
use App\Domain\Audit\Contracts\AuditableEntityInterface;
use App\Models\Concerns\ProtectsPostedJournalEntry;
use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\BelongsToCompany;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\FiduciaryPortal\Models\FiduciaryEntryNote;
use Modules\GeneralLedger\Services\JournalNumberSequence;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\MultiBranch\Concerns\BelongsToBranch;

/**
 * @property Carbon|null $posting_date
 * @property Carbon|null $document_date
 * @property string $ledger_type
 * @property string $journal_type
 * @property int|null $journal_number
 * @property string $fiscal_period_id
 * @property string|null $total_amount
 * @property string $entry_number
 * @property string $status
 * @property string|null $description
 */
final class JournalEntry extends BaseEnterpriseModel implements AuditableEntityInterface
{
    use BelongsToBranch;
    use BelongsToCompany;
    use HasImmutableAuditTrail;
    use ProtectsPostedJournalEntry;

    protected $table = 'journal_entries';

    /**
     * An entry takes its progressive libro giornale number when it is posted, whichever path posts it.
     */
    protected static function booted(): void
    {
        parent::booted();

        self::saving(static function (self $entry): void {
            $becomesPosted = in_array($entry->getAttribute('status'), ['posted', 'reversed'], true)
                && (! $entry->exists || $entry->isDirty('status'));

            if ($becomesPosted) {
                app(JournalNumberSequence::class)->assign($entry);
            }
        });
    }

    protected function casts(): array
    {
        return [
            'posting_date' => 'date',
            'document_date' => 'date',
            'reversal_date' => 'date',
            'total_amount' => 'decimal:4',
            'journal_number' => 'integer',
            'posted_at' => 'datetime',
            'reversed_at' => 'datetime',
            'auto_reverse_on' => 'date',
            'submitted_at' => 'datetime',
            'approved_at' => 'datetime',
            'rejected_at' => 'datetime',
            'fiduciary_verified' => 'boolean',
            'fiduciary_verified_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<JournalBatch, $this>
     */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(JournalBatch::class, 'batch_id');
    }

    /**
     * @return BelongsTo<FiscalPeriod, $this>
     */
    public function fiscalPeriod(): BelongsTo
    {
        return $this->belongsTo(FiscalPeriod::class, 'fiscal_period_id');
    }

    /**
     * @return HasMany<JournalLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(JournalLine::class, 'journal_entry_id')->orderBy('line_number');
    }

    /**
     * @return BelongsTo<self, $this>
     */
    public function reversalEntry(): BelongsTo
    {
        return $this->belongsTo(self::class, 'reversal_journal_entry_id');
    }

    /**
     * @return HasMany<CustomerLedger, $this>
     */
    public function customerLedgerItems(): HasMany
    {
        return $this->hasMany(CustomerLedger::class, 'journal_entry_id');
    }

    /**
     * @return HasMany<SupplierLedger, $this>
     */
    public function supplierLedgerItems(): HasMany
    {
        return $this->hasMany(SupplierLedger::class, 'journal_entry_id');
    }

    /**
     * @return HasMany<AccountingAnomaly, $this>
     */
    public function anomalies(): HasMany
    {
        return $this->hasMany(AccountingAnomaly::class, 'journal_entry_id');
    }

    /**
     * @return HasMany<FiduciaryEntryNote, $this>
     */
    public function fiduciaryNotes(): HasMany
    {
        return $this->hasMany(FiduciaryEntryNote::class, 'journal_entry_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function fiduciaryVerifier(): BelongsTo
    {
        return $this->belongsTo(User::class, 'fiduciary_verified_by');
    }

    /**
     * Whether the lines balance in the accounting currency of the tenant, the currency every balance is read in.
     */
    public function isBalanced(): bool
    {
        $debit = '0';
        $credit = '0';

        foreach ($this->lines()->get(['debit_amount', 'credit_amount', 'functional_debit', 'functional_credit']) as $line) {
            $debit = Decimal::add($debit, (string) ($line->functional_debit ?? $line->debit_amount));
            $credit = Decimal::add($credit, (string) ($line->functional_credit ?? $line->credit_amount));
        }

        return Decimal::compare($debit, $credit) === 0 && Decimal::isPositive($debit);
    }
}
