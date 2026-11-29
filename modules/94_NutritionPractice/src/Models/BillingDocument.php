<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NutritionPractice\Domain\Enums\BillingDocumentKind;
use Modules\NutritionPractice\Domain\Enums\Jurisdiction;
use Modules\NutritionPractice\Domain\Enums\ServiceKind;
use Modules\NutritionPractice\Domain\Enums\TransmissionStatus;

/**
 * Quote or invoice of a patient bridged to the invoicing engine, with the Sistema TS transmission state.
 *
 * @property string $nutrition_record_id
 * @property string|null $care_package_id
 * @property BillingDocumentKind $kind
 * @property Jurisdiction $jurisdiction
 * @property ServiceKind|null $service_kind
 * @property string $currency
 * @property string $net_amount
 * @property string $social_security_amount
 * @property string $vat_amount
 * @property string $stamp_duty_amount
 * @property string $total_amount
 * @property array<string, mixed> $breakdown
 * @property string|null $invoice_id
 * @property string|null $health_expense_id
 * @property TransmissionStatus $transmission_status
 * @property string|null $transmission_protocol
 * @property bool $payment_traceable
 * @property string|null $xml_payload
 */
final class BillingDocument extends BaseEnterpriseModel
{
    protected $table = 'nutrition_billing_documents';

    protected function casts(): array
    {
        return [
            'kind' => BillingDocumentKind::class,
            'jurisdiction' => Jurisdiction::class,
            'service_kind' => ServiceKind::class,
            'transmission_status' => TransmissionStatus::class,
            'breakdown' => 'array',
            'payment_traceable' => 'boolean',
            'net_amount' => 'decimal:2',
            'social_security_amount' => 'decimal:2',
            'vat_amount' => 'decimal:2',
            'stamp_duty_amount' => 'decimal:2',
            'total_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<NutritionRecord, $this> */
    public function record(): BelongsTo
    {
        return $this->belongsTo(NutritionRecord::class, 'nutrition_record_id');
    }

    /** @return BelongsTo<CarePackage, $this> */
    public function carePackage(): BelongsTo
    {
        return $this->belongsTo(CarePackage::class, 'care_package_id');
    }
}
