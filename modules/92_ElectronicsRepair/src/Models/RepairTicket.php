<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\DamageType;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Domain\Enums\FmiStatus;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;

/**
 * Repair ticket of a device at the counter. The unlock PIN and pattern are stored encrypted, only for the duration of the repair, and wiped
 * at pickup (see CredentialVault): they never appear in a resource or in the serialised model.
 *
 * @property string $ticket_number
 * @property string $tracking_token
 * @property string|null $contact_id
 * @property string $customer_name
 * @property string|null $customer_phone
 * @property string|null $customer_email
 * @property string $customer_locale
 * @property NotifyChannel $notify_channel
 * @property DeviceType $device_type
 * @property string|null $device_brand
 * @property string|null $device_model
 * @property string $imei_or_serial
 * @property bool $imei_valid
 * @property FmiStatus $fmi_status
 * @property DamageType $damage_type
 * @property string|null $problem_description
 * @property bool $liquid_damage_no_warranty
 * @property bool $untestable_on_intake_blank_screen
 * @property string|null $ephemeral_encrypted_passcode
 * @property string|null $ephemeral_encrypted_pattern
 * @property bool $auto_wipe_on_pickup
 * @property Carbon|null $passcode_wiped_at
 * @property string|null $esd_tray_number
 * @property string|null $loaner_device_id
 * @property string|null $customer_signature_data
 * @property Carbon|null $estimated_completion_at
 * @property int|null $promised_minutes
 * @property TicketStatus $status
 * @property string $quoted_amount
 * @property string $extra_quote_amount
 * @property string $currency
 * @property string|null $b2b_dealer_account_id
 * @property string|null $invoice_id
 * @property Carbon|null $intake_at
 * @property Carbon|null $ready_at
 * @property Carbon|null $delivered_at
 */
final class RepairTicket extends BaseEnterpriseModel
{
    protected $table = 'erepair_tickets';

    /** @var list<string> */
    protected $hidden = ['ephemeral_encrypted_passcode', 'ephemeral_encrypted_pattern', 'customer_signature_data'];

    /**
     * The credentials and the signature image never enter the immutable ledger: a wipe must leave no copy of them anywhere.
     *
     * @var list<string>
     */
    protected array $auditExclude = ['ephemeral_encrypted_passcode', 'ephemeral_encrypted_pattern', 'customer_signature_data'];

    /**
     * @param  array<string, mixed>  $attributes
     * @return array<string, mixed>
     */
    public function auditPayload(array $attributes): array
    {
        return array_diff_key($attributes, array_flip($this->auditExclude));
    }

    protected function casts(): array
    {
        return [
            'notify_channel' => NotifyChannel::class,
            'device_type' => DeviceType::class,
            'imei_valid' => 'boolean',
            'fmi_status' => FmiStatus::class,
            'damage_type' => DamageType::class,
            'liquid_damage_no_warranty' => 'boolean',
            'untestable_on_intake_blank_screen' => 'boolean',
            'auto_wipe_on_pickup' => 'boolean',
            'passcode_wiped_at' => 'datetime',
            'estimated_completion_at' => 'datetime',
            'promised_minutes' => 'integer',
            'status' => TicketStatus::class,
            'quoted_amount' => 'decimal:2',
            'extra_quote_amount' => 'decimal:2',
            'intake_at' => 'datetime',
            'ready_at' => 'datetime',
            'delivered_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<DiagnosticChecklist, $this>
     */
    public function checklists(): HasMany
    {
        return $this->hasMany(DiagnosticChecklist::class, 'ticket_id');
    }

    /**
     * @return HasMany<TicketPart, $this>
     */
    public function parts(): HasMany
    {
        return $this->hasMany(TicketPart::class, 'ticket_id');
    }

    /**
     * @return HasMany<QuoteUpdate, $this>
     */
    public function quoteUpdates(): HasMany
    {
        return $this->hasMany(QuoteUpdate::class, 'ticket_id')->orderBy('created_at');
    }

    /**
     * @return HasMany<UnclaimedReminder, $this>
     */
    public function reminders(): HasMany
    {
        return $this->hasMany(UnclaimedReminder::class, 'ticket_id')->orderBy('days_threshold');
    }

    /**
     * @return BelongsTo<LoanerDevice, $this>
     */
    public function loaner(): BelongsTo
    {
        return $this->belongsTo(LoanerDevice::class, 'loaner_device_id');
    }

    /**
     * @return BelongsTo<DealerAccount, $this>
     */
    public function dealer(): BelongsTo
    {
        return $this->belongsTo(DealerAccount::class, 'b2b_dealer_account_id');
    }

    public function hasStoredCredentials(): bool
    {
        return $this->ephemeral_encrypted_passcode !== null || $this->ephemeral_encrypted_pattern !== null;
    }

    /** Quoted price plus the approved microscope updates. */
    public function totalDue(): string
    {
        return number_format((float) $this->quoted_amount + (float) $this->extra_quote_amount, 2, '.', '');
    }
}
