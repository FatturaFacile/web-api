<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Strategies;

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Application\Services\SwissPain001Service;
use Modules\TaxPaymentCompliance\Application\Services\SwissTaxScheduleService;
use Modules\TaxPaymentCompliance\Application\Services\TaxReferenceRepository;
use Modules\TaxPaymentCompliance\Domain\Enums\InstallmentStatus;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Services\SwissTaxInterestCalculator;
use Modules\TaxPaymentCompliance\Domain\Strategies\ITaxPaymentComplianceStrategy;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallment;

/**
 * Switzerland: ESTV VAT (effective quarterly or net tax rate semi-annual), Verrechnungssteuer 35%, IFD and cantonal / municipal installments with
 * remunerative and default interest, and the ISO 20022 pain.001 payment order built from the QR-bills of the tax authorities.
 */
final readonly class ChEstvCantonalTaxInstallmentsStrategy implements ITaxPaymentComplianceStrategy
{
    public function __construct(
        private SwissTaxScheduleService $schedules,
        private SwissPain001Service $pain001,
        private SwissTaxInterestCalculator $interest,
        private TaxReferenceRepository $reference,
    ) {}

    public function country(): string
    {
        return 'CH';
    }

    public function exportFormats(): array
    {
        return ['pain.001.001.03', 'pain.001.001.09'];
    }

    public function checkCompliance(array $subject): array
    {
        $schedule = $this->schedules->find((string) $subject['schedule_id']);
        $issues = [];

        foreach ($schedule->installments as $installment) {
            /** @var SwissTaxInstallment $installment */
            $open = Cents::from($installment->billed_amount) - Cents::from($installment->paid_amount);
            $path = 'installments.'.$installment->installment_number;

            if ($installment->status === InstallmentStatus::Overdue) {
                $issues[] = ['path' => $path, 'code' => 'CH_INSTALLMENT_OVERDUE', 'params' => ['number' => (int) $installment->installment_number, 'due' => CarbonImmutable::parse($installment->due_date)->toDateString()]];
            }

            if ($open > 0 && (array) $installment->qr_bill_data === []) {
                $issues[] = ['path' => $path, 'code' => 'CH_QR_BILL_MISSING', 'params' => ['number' => (int) $installment->installment_number]];
            }
        }

        return $issues;
    }

    public function latePaymentCost(array $input): array
    {
        $rule = $this->reference->swissRule((string) $input['authority_level'], (string) ($input['canton_code'] ?? ''), $input['vat_method'] ?? null, (int) $input['tax_year']);
        $due = CarbonImmutable::parse((string) $input['due_date']);
        $paid = CarbonImmutable::parse((string) $input['payment_date']);
        $amount = Cents::from($input['amount']);
        $result = $this->interest->calculate(
            [['due_date' => $due->toDateString(), 'billed' => $amount, 'paid' => $amount, 'payment_date' => $paid->toDateString()]],
            $paid, (float) $rule->remunerative_rate, (float) $rule->default_rate, (int) $rule->day_basis, (int) $rule->grace_days,
        );

        return [
            'default_interest_rate' => (float) $rule->default_rate,
            'remunerative_interest_rate' => (float) $rule->remunerative_rate,
            'day_basis' => (int) $rule->day_basis,
            'default_interest' => Cents::format($result['default']),
            'remunerative_interest' => Cents::format($result['remunerative']),
            'lines' => $result['lines'],
        ];
    }

    public function export(string $subjectId, string $format, array $options = []): array
    {
        if (! in_array($format, $this->exportFormats(), true)) {
            throw TaxPaymentRuleViolation::because('EXPORT_FORMAT_UNKNOWN', ['format' => $format]);
        }

        $export = $this->pain001->generate(
            $subjectId,
            $options['installment_ids'] ?? null,
            $options['execution_date'] ?? null,
            substr($format, -2),
            $options['user_id'] ?? null,
            $options['locale'] ?? null,
        );

        return ['content' => (string) $export->xml_content, 'file_name' => $export->message_id.'.xml', 'mime' => 'application/xml'];
    }
}
