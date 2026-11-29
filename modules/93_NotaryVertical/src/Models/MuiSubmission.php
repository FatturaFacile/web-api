<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;

/**
 * Electronic fulfilment of a deed (MUI in Italy, Grundbuch and ZEFIX notification in Switzerland) with its tax liquidation.
 *
 * @property string $dossier_id
 * @property MuiStatus $status
 * @property string $jurisdiction
 * @property string $currency
 * @property string $taxable_base
 * @property string $registration_tax
 * @property string $mortgage_tax
 * @property string $cadastral_tax
 * @property string $stamp_duty
 * @property string $mortgage_fee
 * @property string $substitute_tax
 * @property string $first_home_credit
 * @property string $land_registry_fee
 * @property string $transfer_duty
 * @property string $stamp_emolument
 * @property string $real_estate_gain_tax
 * @property string $total_taxes
 * @property array<string, mixed>|null $calculation
 * @property string|null $xml_payload
 * @property CarbonInterface|null $generated_at
 * @property CarbonInterface|null $transmitted_at
 * @property string|null $registration_number
 * @property CarbonInterface|null $registration_date
 * @property string|null $transcription_note_number
 * @property CarbonInterface|null $transcription_date
 * @property string|null $conservatoria
 * @property bool $transcription_clean
 * @property string|null $cadastral_transfer_reference
 * @property string|null $rejection_reason
 */
final class MuiSubmission extends BaseEnterpriseModel
{
    protected $table = 'notary_mui_submissions';

    protected function casts(): array
    {
        return [
            'status' => MuiStatus::class,
            'generated_at' => 'datetime',
            'transmitted_at' => 'datetime',
            'registration_date' => 'date',
            'transcription_date' => 'date',
            'transcription_clean' => 'boolean',
            'calculation' => 'array',
            'taxable_base' => 'decimal:2',
            'registration_tax' => 'decimal:2',
            'mortgage_tax' => 'decimal:2',
            'cadastral_tax' => 'decimal:2',
            'stamp_duty' => 'decimal:2',
            'mortgage_fee' => 'decimal:2',
            'substitute_tax' => 'decimal:2',
            'first_home_credit' => 'decimal:2',
            'land_registry_fee' => 'decimal:2',
            'transfer_duty' => 'decimal:2',
            'stamp_emolument' => 'decimal:2',
            'real_estate_gain_tax' => 'decimal:2',
            'total_taxes' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<DeedDossier, $this> */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(DeedDossier::class, 'dossier_id');
    }
}
