<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use App\Models\Contact;
use App\Models\Invoice;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Domain\Services\SanpCodes;

/**
 * A debt position of the pagoPA national node (GPD / ACA): the amount a debtor owes the creditor institution, identified by the IUV and the 18-digit notice
 * number, optionally an installment plan and a split over several beneficiary accounts, linked to the invoice it collects.
 *
 * @property string $config_id
 * @property string|null $company_id
 * @property string|null $customer_id
 * @property string|null $invoice_id
 * @property string $iuv
 * @property string $notice_number
 * @property string|null $cbill_code
 * @property string|null $causale
 * @property string|null $debtor_fiscal_code
 * @property string $debtor_full_name
 * @property int $amount_cents
 * @property int $paid_amount_cents
 * @property string $currency
 * @property Carbon $due_date
 * @property Carbon|null $validity_date
 * @property bool $is_installment_plan
 * @property list<array<string, mixed>>|null $multi_beneficiary_splits
 * @property GpdSyncStatus $gpd_sync_status
 * @property PaymentStatus $payment_status
 * @property string|null $aca_external_id
 * @property Carbon|null $gpd_published_at
 * @property string|null $app_io_message_id
 * @property Carbon|null $app_io_notified_at
 * @property string|null $notice_pdf_path
 */
final class PagoPaDebtPosition extends BaseEnterpriseModel
{
    protected $table = 'pagopa_debt_positions';

    protected function casts(): array
    {
        return [
            'amount_cents' => 'integer',
            'paid_amount_cents' => 'integer',
            'due_date' => 'date',
            'validity_date' => 'date',
            'is_installment_plan' => 'boolean',
            'multi_beneficiary_splits' => 'array',
            'gpd_sync_status' => GpdSyncStatus::class,
            'payment_status' => PaymentStatus::class,
            'gpd_published_at' => 'datetime',
            'app_io_notified_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PagoPaIntermediaryConfig, $this>
     */
    public function config(): BelongsTo
    {
        return $this->belongsTo(PagoPaIntermediaryConfig::class, 'config_id');
    }

    /**
     * @return BelongsTo<Invoice, $this>
     */
    public function invoice(): BelongsTo
    {
        return $this->belongsTo(Invoice::class, 'invoice_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return HasMany<PagoPaInstallment, $this>
     */
    public function installments(): HasMany
    {
        return $this->hasMany(PagoPaInstallment::class, 'debt_position_id')->orderBy('installment_number');
    }

    /**
     * @return HasMany<PagoPaRtReceipt, $this>
     */
    public function receipts(): HasMany
    {
        return $this->hasMany(PagoPaRtReceipt::class, 'debt_position_id');
    }

    public function qrPayload(): string
    {
        return SanpCodes::qrPayload($this->notice_number, (string) $this->config?->creditor_fiscal_code, $this->amount_cents);
    }

    public function outstandingCents(): int
    {
        return max(0, $this->amount_cents - $this->paid_amount_cents);
    }

    /**
     * A published position that still has an open amount can be paid at a PSP.
     */
    public function isPayable(): bool
    {
        return in_array($this->gpd_sync_status, [GpdSyncStatus::Published, GpdSyncStatus::Updated], true)
            && in_array($this->payment_status, [PaymentStatus::Unpaid, PaymentStatus::PartiallyPaid], true);
    }
}
