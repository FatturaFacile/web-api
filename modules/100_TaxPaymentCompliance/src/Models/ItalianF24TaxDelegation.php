<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Status;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;

/**
 * Aggregate root of a Modello F24 (ordinario / semplificato / accise): taxpayer, sections, lines, offsets, transmission channel and the lifecycle draft, validated, exported, paid reconciled.

 *
 * @property F24ModelType $model_type
 * @property F24Status $status
 * @property TransmissionChannel $transmission_channel
 * @property CarbonInterface|null $payment_due_date
 * @property CarbonInterface|null $exported_at
 * @property CarbonInterface|null $quietanza_paid_on
 */
final class ItalianF24TaxDelegation extends BaseEnterpriseModel
{
    protected $table = 'tpc_f24_delegations';

    protected function casts(): array
    {
        return [
            'model_type' => F24ModelType::class,
            'status' => F24Status::class,
            'transmission_channel' => TransmissionChannel::class,
            'payment_due_date' => 'date',
            'sections' => 'array',
            'section_subtotals' => 'array',
            'compile_sources' => 'array',
            'total_debit' => 'decimal:2',
            'total_credit_offset' => 'decimal:2',
            'final_net_balance' => 'decimal:2',
            'exported_at' => 'datetime',
            'quietanza_paid_on' => 'date',
        ];
    }

    /**
     * @return HasMany<F24TaxLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(F24TaxLine::class, 'f24_id')->orderBy('position');
    }
}
