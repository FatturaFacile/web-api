<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\OutpatientSurgeryClinic\Application\Commands\InvoiceClaimsCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ClaimStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Creates one invoice per claim of the episode through the invoicing engine: the covered amount to each insurer (the billing contact is named by the
 * caller) and the patient balance to the patient. The first invoice becomes the invoice of the episode; the fee shares are reconciled against the cash
 * received on all of them.
 */
final class InvoiceClaimsHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ProcedureFinder $finder,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @return Collection<int, ClinicInsuranceClaim>
     *
     * @throws ClinicException procedure_not_found, procedure_not_completed, claims_not_split, payer_contact_required, customer_required
     */
    public function handle(InvoiceClaimsCommand $command): Collection
    {
        $procedure = $this->finder->find($command->procedureId);

        if ($procedure->status !== ProcedureStatus::COMPLETED) {
            throw ClinicException::because('procedure_not_completed', ['status' => $procedure->status->value]);
        }

        $claims = ClinicInsuranceClaim::query()->where('surgical_procedure_id', $procedure->id)->where('status', ClaimStatus::DRAFT->value)->orderBy('sequence')->get();

        if ($claims->isEmpty()) {
            throw ClinicException::because('claims_not_split');
        }

        // Every contact is resolved before the first invoice is created.
        $contacts = [];

        foreach ($claims as $claim) {
            if ($this->amountOf($claim) <= 0) {
                continue;
            }

            $contactId = $claim->payer_type === PayerType::SELF_PAY ? $procedure->customer_id : ($command->payerContacts[$claim->sequence] ?? null);

            if ($contactId === null) {
                throw ClinicException::because($claim->payer_type === PayerType::SELF_PAY ? 'customer_required' : 'payer_contact_required', ['sequence' => $claim->sequence]);
            }

            if (! Contact::query()->whereKey($contactId)->exists()) {
                throw ClinicException::because('payer_contact_required', ['sequence' => $claim->sequence]);
            }

            $contacts[$claim->sequence] = (string) $contactId;
        }

        return DB::transaction(function () use ($procedure, $claims, $contacts, $command): Collection {
            foreach ($claims as $claim) {
                $amount = $this->amountOf($claim);

                if ($amount <= 0) {
                    continue;
                }

                $invoice = $this->invoicing->createInvoice($this->header($procedure, $contacts[$claim->sequence], $command->userId), [$this->item($procedure, $claim, $amount)]);

                $claim->update(['invoice_id' => (string) $invoice->id, 'status' => ClaimStatus::INVOICED->value]);

                if ($procedure->invoice_id === null) {
                    $procedure->update(['invoice_id' => (string) $invoice->id]);
                }
            }

            $this->audit->event('CLAIMS_INVOICED', $procedure, ['claims' => $claims->count()]);

            return $claims->fresh();
        });
    }

    private function amountOf(ClinicInsuranceClaim $claim): float
    {
        return round((float) ($claim->payer_type === PayerType::SELF_PAY ? $claim->patient_amount : $claim->covered_amount), 2);
    }

    /**
     * @return array<string, mixed>
     */
    private function header(SurgicalProcedure $procedure, string $contactId, ?string $userId): array
    {
        $header = [
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'contact_id' => $contactId,
            'invoice_type' => 'standard',
            'document_type' => 'TD01',
            'date' => now()->toDateString(),
            'currency' => $procedure->currency,
            'jurisdiction' => $procedure->jurisdiction->value,
            'notes' => $procedure->procedure_code,
            'created_by' => $userId,
        ];

        if ($procedure->jurisdiction === Jurisdiction::IT) {
            $header['vat_nature'] = (string) config('outpatient_surgery_clinic.italy.healthcare_vat_nature');
        }

        return $header;
    }

    /**
     * @return array<string, mixed>
     */
    private function item(SurgicalProcedure $procedure, ClinicInsuranceClaim $claim, float $amount): array
    {
        return [
            'description' => trim($procedure->procedure_name.' ('.$procedure->procedure_code.') — '.$claim->payer_name),
            'quantity' => 1,
            'unit_price' => $amount,
            'tax_rate' => 0.0,
        ] + ($procedure->jurisdiction === Jurisdiction::IT ? ['natura' => (string) config('outpatient_surgery_clinic.italy.healthcare_vat_nature')] : []);
    }
}
