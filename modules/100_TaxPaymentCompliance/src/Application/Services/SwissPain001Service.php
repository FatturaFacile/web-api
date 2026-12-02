<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Exceptions\Pain001Exception;
use App\Services\Banking\Iso20022\Pain001Message;
use App\Services\Banking\Iso20022\Pain001Payment;
use App\Services\Banking\Iso20022\Pain001Version;
use App\Services\Banking\Iso20022\Pain001XmlBuilder;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\Enums\InstallmentStatus;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\Pain001Export;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallment;

/**
 * ISO 20022 pain.001 payment order (Swiss Payment Standards, version 03 or 09) of the open amount of the installments whose QR-bill was read from the
 * invoice of the tax authority. The QR reference (QRR) or creditor reference (SCOR) of every bill travels in the structured remittance information.
 */
final readonly class SwissPain001Service
{
    public function __construct(
        private SwissTaxScheduleService $schedules,
        private Pain001XmlBuilder $builder,
        private TaxpayerProfileService $profiles,
        private TaxPaymentDictionary $dictionary,
        private TenantContext $tenantContext,
    ) {}

    /**
     * @param  list<string>|null  $installmentIds  null = every unpaid installment with a QR-bill
     */
    public function generate(string $scheduleId, ?array $installmentIds, ?string $executionDate, string $version, ?string $userId, ?string $locale): Pain001Export
    {
        $schedule = $this->schedules->find($scheduleId);
        $profile = $this->profiles->current();

        if ($profile->debtor_iban === null || $profile->taxpayer_name === null) {
            throw TaxPaymentRuleViolation::because('PAIN_NO_DEBTOR');
        }

        $installments = $schedule->installments
            ->filter(static fn (SwissTaxInstallment $item): bool => $item->status !== InstallmentStatus::Paid && ($installmentIds === null || in_array((string) $item->id, $installmentIds, true)))
            ->values();

        $payments = [];

        foreach ($installments as $installment) {
            $bill = (array) $installment->qr_bill_data;

            if ($bill === []) {
                if ($installmentIds !== null) {
                    throw TaxPaymentRuleViolation::because('PAIN_REFERENCE_MISSING', ['number' => $installment->installment_number]);
                }

                continue;
            }

            $open = Cents::from($installment->billed_amount) - Cents::from($installment->paid_amount);

            if ($open <= 0) {
                continue;
            }

            $payments[] = new Pain001Payment(
                creditorName: (string) ($bill['creditor']['name'] ?? ''),
                creditorIban: (string) $bill['iban'],
                amount: $open / 100,
                currency: (string) ($bill['currency'] ?? 'CHF'),
                endToEndId: substr('TAX'.$schedule->tax_year.'-'.$installment->installment_number.'-'.substr((string) $installment->id, -8), 0, 35),
                reference: $bill['reference'] ?? null,
                remittanceText: $this->dictionary->text($locale, 'TAXPAY.DOC.PAIN_REMITTANCE', ['authority' => $this->dictionary->text($locale, 'TAXPAY.V.authority.'.$schedule->authority_level->value), 'year' => $schedule->tax_year, 'number' => $installment->installment_number]),
            );
        }

        $now = CarbonImmutable::now();
        $messageId = 'TAX'.$now->format('YmdHis').substr(str_replace('-', '', (string) $schedule->id), 0, 8);
        $message = new Pain001Message(
            messageId: $messageId,
            createdAt: $now,
            initiatorName: (string) $profile->taxpayer_name,
            paymentInfoId: $messageId.'-1',
            executionDate: CarbonImmutable::parse($executionDate ?? $now->addDay()->toDateString()),
            debtorName: (string) $profile->taxpayer_name,
            debtorIban: (string) $profile->debtor_iban,
            debtorBic: null,
            payments: $payments,
        );

        try {
            $xml = $this->builder->build($message, Pain001Version::from($version));
        } catch (Pain001Exception $exception) {
            throw TaxPaymentRuleViolation::because($payments === [] ? 'PAIN_NO_INSTALLMENTS' : 'PAIN_REJECTED', ['reason' => $exception->getMessage()]);
        }

        $export = Pain001Export::create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'schedule_id' => $schedule->id,
            'message_id' => $messageId,
            'schema_version' => 'pain.001.001.'.$version,
            'transactions_count' => count($payments),
            'control_sum' => $message->controlSum(),
            'installment_ids' => $installments->pluck('id')->all(),
            'xml_content' => $xml,
            'xml_hash' => hash('sha256', $xml),
            'created_by' => $userId,
        ]);

        $schedule->update(['last_pain001_export_id' => $export->id]);

        return $export;
    }

    public function find(string $exportId): Pain001Export
    {
        return Pain001Export::query()->find($exportId) ?? throw TaxPaymentRuleViolation::because('SCHEDULE_NOT_FOUND', [], 404);
    }
}
