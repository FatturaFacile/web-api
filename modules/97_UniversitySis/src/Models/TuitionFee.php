<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\UniversitySis\Domain\Enums\FeeComponent;
use Modules\UniversitySis\Domain\Enums\PaymentStatus;
use Modules\UniversitySis\Domain\Enums\TuitionRegime;

/**
 * Row of a fee assessment: an installment of the student (ISEE-U with PagoPA, or semester fee with QR-bill) or the intercantonal CIU contribution.
 *
 * @property string $student_career_id
 * @property string $assessment_id
 * @property string $academic_year
 * @property TuitionRegime $regime
 * @property FeeComponent $component
 * @property bool $no_tax_area_applied
 * @property ?int $merit_cfu_by_aug10
 * @property string $merit_reduction_amount
 * @property bool $dsu_scholarship_exempt
 * @property ?string $intercantonal_ciu_contribution_amount
 * @property ?string $intercantonal_debtor_canton
 * @property int $installment_number
 * @property int $installments_total
 * @property string $amount
 * @property string $currency
 * @property CarbonInterface $due_date
 * @property PaymentStatus $payment_status
 * @property ?CarbonInterface $paid_at
 * @property ?string $pagopa_iuv_reference
 * @property ?string $qr_bill_reference
 * @property ?CarbonInterface $reported_to_730_precompilato_at
 */
final class TuitionFee extends BaseEnterpriseModel
{
    protected $table = 'uni_tuition_isee_ciu_fees';

    protected function casts(): array
    {
        return [
            'regime' => TuitionRegime::class,
            'component' => FeeComponent::class,
            'no_tax_area_applied' => 'boolean',
            'merit_cfu_by_aug10' => 'integer',
            'merit_reduction_amount' => 'decimal:2',
            'dsu_scholarship_exempt' => 'boolean',
            'intercantonal_ciu_contribution_amount' => 'decimal:2',
            'installment_number' => 'integer',
            'installments_total' => 'integer',
            'amount' => 'decimal:2',
            'due_date' => 'date',
            'payment_status' => PaymentStatus::class,
            'paid_at' => 'datetime',
            'reported_to_730_precompilato_at' => 'datetime',
        ];
    }
}
