<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Models\Contact;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\MandateStatus;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\CollectionRemittances\Domain\Services\BankingIdentifiers;
use Modules\CollectionRemittances\Domain\Services\QrrReference;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Models\DirectDebitMandate;
use Modules\Invoicing\Models\InvoiceInstallment;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Treasury\Models\BankAccount;

/**
 * Turns an open invoice installment into the line of a remittance and decides whether it can be remitted: the customer banking coordinates
 * (ABI / CAB for the Ri.Ba.), the active signed mandate (SDD, LSV+, BDD) and the business rules of the schemes (B2B, eBill, single use mandates).
 */
final class RemittanceLineBuilder
{
    public function __construct(private readonly BankingCollectionStrategyResolver $resolver) {}

    /**
     * @param  array<string, true>  $usedMandates  Mandates already placed in the batch under construction (updated here)
     * @return array{line: RemittanceLine, mandate: DirectDebitMandate|null, customer: Contact, errors: list<string>, refund_window_ends_at: string|null}
     */
    public function build(InvoiceInstallment $installment, string $openAmount, BatchType $type, BankAccount $bank, string $country, string $executionDate, int $batchNumber, int $sequence, array &$usedMandates = [], ?DirectDebitMandate $mandateOverride = null, ?MandateSequenceType $sequenceOverride = null): array
    {
        $invoice = SalesInvoice::query()->findOrFail($installment->invoice_id);
        $customer = Contact::query()->with('addresses')->findOrFail($invoice->contact_id);
        $name = trim((string) ($customer->company_name ?: trim($customer->first_name.' '.$customer->last_name)));
        $address = $customer->addresses->firstWhere('is_default', true) ?? $customer->addresses->first();
        $fiscalId = strtoupper((string) ($customer->vat_number ?: ($customer->fiscal_code ?: $customer->uid_number)));
        $errors = [];

        $mandate = null;
        $debtorIban = (string) ($customer->iban ?? '');

        if ($type->isDirectDebit()) {
            $mandate = $mandateOverride ?? $this->mandateFor($customer->id, $type, $bank->id);

            if ($mandate === null) {
                $errors[] = 'missing_active_mandate';
            } else {
                $debtorIban = $mandate->debtor_iban;

                // An override is a mandate already collected with (file regeneration): its rules were checked when the batch was created.
                if ($mandateOverride === null) {
                    array_push($errors, ...$this->mandateErrors($mandate, $usedMandates));
                }

                $usedMandates[$mandate->id] = true;
            }
        }

        $abiCab = $debtorIban !== '' ? BankingIdentifiers::abiCabFromIban($debtorIban) : null;
        $sequenceType = $sequenceOverride ?? $mandate?->sequence_type;

        // A second collection of the same mandate inside one batch is a recurrent one.
        if ($mandate !== null && $sequenceOverride === null && $sequenceType === MandateSequenceType::FRST && isset($usedMandates['seq:'.$mandate->id])) {
            $sequenceType = MandateSequenceType::RCUR;
        }

        if ($mandate !== null) {
            $usedMandates['seq:'.$mandate->id] = true;
        }

        $qrr = null;

        if ($mandate !== null && $mandate->scheme_type->isSwiss()) {
            $qrr = QrrReference::build((string) preg_replace('/\D/', '', (string) $mandate->esr_qrr_reference_prefix), sprintf('%06d%04d', $batchNumber % 1000000, $sequence));
        }

        $line = new RemittanceLine(
            itemId: (string) $installment->id,
            endToEndId: $type === BatchType::CBI_RIBA ? sprintf('%04d%06d', $batchNumber % 10000, $sequence) : sprintf('B%06d-%04d-%s', $batchNumber % 1000000, $sequence, substr(str_replace('-', '', (string) $installment->id), 0, 8)),
            amount: $openAmount,
            dueDate: $installment->due_date->toDateString(),
            debtorName: $mandate?->debtor_name ?? $name,
            debtorFiscalId: $fiscalId,
            debtorIban: $debtorIban,
            invoiceReference: (string) $invoice->invoice_number,
            invoiceDate: $invoice->date->toDateString(),
            debtorBic: $mandate?->debtor_bic,
            debtorStreet: $address === null ? '' : trim($address->street.' '.$address->house_number),
            debtorPostalCode: (string) ($address->postal_code ?? ''),
            debtorCity: (string) ($address->city ?? ''),
            debtorProvince: (string) ($address->state_canton ?? ''),
            debtorCountry: (string) ($address->country ?? $customer->country ?? 'IT'),
            debtorAbi: $abiCab['abi'] ?? null,
            debtorCab: $abiCab['cab'] ?? null,
            mandateReference: $mandate?->unique_mandate_reference,
            mandateSignedAt: $mandate?->signed_at?->toDateString(),
            sequenceType: $sequenceType,
            scheme: $mandate?->scheme_type,
            qrrReference: $qrr,
        );

        array_push($errors, ...$this->resolver->resolve($country, $type)->lineErrors($type, $line));

        // The 8-week unconditional refund right of the SEPA Core debtor starts at the collection date.
        $refundEnds = $mandate?->scheme_type === SchemeType::SEPA_SDD_CORE ? date('Y-m-d', (int) strtotime($executionDate.' +8 weeks')) : null;

        return ['line' => $line, 'mandate' => $mandate, 'customer' => $customer, 'errors' => array_values(array_unique($errors)), 'refund_window_ends_at' => $refundEnds];
    }

    /**
     * The mandate a customer is collected with: active, of the scheme of the batch type and of this bank account (or of none in particular).
     */
    public function mandateFor(string $customerId, BatchType $type, string $bankAccountId): ?DirectDebitMandate
    {
        $schemes = match ($type) {
            BatchType::SEPA_SDD_PAIN_008 => [SchemeType::SEPA_SDD_CORE->value, SchemeType::SEPA_SDD_B2B->value],
            BatchType::CH_LSV_PLUS => [SchemeType::CH_LSV_PLUS->value],
            BatchType::CH_POSTFINANCE_BDD => [SchemeType::CH_POSTFINANCE_BDD->value],
            default => [],
        };

        if ($schemes === []) {
            return null;
        }

        return DirectDebitMandate::query()
            ->where('customer_id', $customerId)
            ->where('status', MandateStatus::ACTIVE->value)
            ->whereIn('scheme_type', $schemes)
            ->where(static fn ($query) => $query->whereNull('company_bank_account_id')->orWhere('company_bank_account_id', $bankAccountId))
            ->orderByDesc('signed_at')
            ->first();
    }

    /**
     * Business rules of the mandate for a collection.
     *
     * @param  array<string, true>  $usedMandates
     * @return list<string>
     */
    private function mandateErrors(DirectDebitMandate $mandate, array $usedMandates): array
    {
        $errors = [];

        if ($mandate->signed_at === null || $mandate->signed_mandate_document_path === null) {
            $errors[] = 'mandate_not_signed';
        }

        if ($mandate->ebill_direct_debit_active) {
            $errors[] = 'ebill_direct_debit_active';
        }

        if ($mandate->scheme_type === SchemeType::SEPA_SDD_B2B) {
            if (! $mandate->debtor_is_business) {
                $errors[] = 'b2b_requires_business_debtor';
            }

            if (! $mandate->bank_mandate_registered) {
                $errors[] = 'b2b_bank_mandate_not_registered';
            }
        }

        if ($mandate->sequence_type->closesMandate() && isset($usedMandates[$mandate->id])) {
            $errors[] = 'mandate_single_use';
        }

        return $errors;
    }
}
