<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Modules\CollectionRemittances\Domain\Data\GeneratedArtifact;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Services\BankingIdentifiers;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;
use Modules\CollectionRemittances\Models\DirectDebitMandate;
use Modules\Treasury\Models\BankAccount;

/**
 * Builds the context and the lines of a batch and has the strategy of the country generate its files, kept in the private storage.
 */
final class RemittanceFileGenerator
{
    public function __construct(
        private readonly BankingCollectionStrategyResolver $resolver,
        private readonly RemittanceLineBuilder $lines,
        private readonly RemittanceFileStore $store,
    ) {}

    public function context(CollectionRemittanceBatch $batch, BankAccount $bank, Tenant $tenant): RemittanceContext
    {
        $abiCab = BankingIdentifiers::abiCabFromIban((string) $bank->iban);

        return new RemittanceContext(
            batchType: $batch->batch_type,
            accountingMode: $batch->accounting_mode,
            batchNumber: $batch->batch_number,
            remittanceDate: $batch->remittance_date->toDateString(),
            executionDate: $batch->execution_date->toDateString(),
            currency: $batch->currency,
            creditorName: (string) ($tenant->legal_name ?: $tenant->name),
            creditorIban: (string) $bank->iban,
            creditorFiscalId: (string) ($tenant->vat_number ?: ($tenant->fiscal_code ?: $tenant->uid_number)),
            creditorCountry: (string) $tenant->country,
            creditorBic: $bank->bic_swift,
            creditorIdentifier: $batch->creditor_identifier,
            siaCode: $batch->sia_code,
            creditorAbi: $abiCab['abi'] ?? null,
            creditorCab: $abiCab['cab'] ?? null,
            creditorAccountNumber: BankingIdentifiers::accountFromIban((string) $bank->iban),
            advancePercentage: (string) $batch->advance_percentage,
            advanceAmount: (string) $batch->advance_amount,
            factorName: (string) $batch->factor_name,
            factorIban: (string) $batch->factor_iban,
            pain008Version: (string) ($batch->pain008_version ?: '001.08'),
            bankName: (string) $bank->bank_name,
            generatedAt: CarbonImmutable::now()->format('Y-m-d H:i:s'),
        );
    }

    /**
     * The lines of an existing batch, as they were remitted (mandate and sequence type of the item, not the present ones).
     *
     * @return list<RemittanceLine>
     */
    public function linesOf(CollectionRemittanceBatch $batch, BankAccount $bank, Tenant $tenant): array
    {
        $lines = [];
        $used = [];
        $sequence = 0;

        foreach ($batch->items()->orderBy('created_at')->orderBy('id')->get() as $item) {
            $sequence++;
            $mandate = $item->mandate_id === null ? null : DirectDebitMandate::query()->find($item->mandate_id);
            $built = $this->lines->build(
                $item->installment()->firstOrFail(),
                (string) $item->amount,
                $batch->batch_type,
                $bank,
                (string) $tenant->country,
                $batch->execution_date->toDateString(),
                $batch->batch_number,
                $sequence,
                $used,
                $mandate,
                $item->sequence_type,
            );
            $lines[] = $this->frozen($built['line'], $item);
        }

        return $lines;
    }

    /**
     * Generates the files of the batch and stores them; the batch moves to FILE_GENERATED.
     *
     * @return list<GeneratedArtifact>
     */
    public function generate(CollectionRemittanceBatch $batch, BankAccount $bank, Tenant $tenant): array
    {
        $strategy = $this->resolver->resolve((string) $tenant->country, $batch->batch_type);
        $artifacts = $strategy->generate($this->context($batch, $bank, $tenant), $this->linesOf($batch, $bank, $tenant));
        $update = [];

        foreach ($artifacts as $artifact) {
            $path = $this->store->storeArtifact((string) $batch->tenant_id, (string) $batch->id, $artifact);

            match ($artifact->kind) {
                'main' => $update += ['generated_file_path' => $path, 'generated_file_name' => $artifact->fileName, 'generated_file_sha256' => $artifact->sha256()],
                'assifact' => $update += ['assifact_xml_file_path' => $path] + ($batch->batch_type === BatchType::INVOICE_ADVANCE_SBF ? ['generated_file_path' => $path, 'generated_file_name' => $artifact->fileName, 'generated_file_sha256' => $artifact->sha256()] : []),
                'fatturapa_cession' => $update += ['fatturapa_cession_xml_path' => $path],
                'cession_bordereau' => $update += ['cession_bordereau_path' => $path, 'generated_file_path' => $path, 'generated_file_name' => $artifact->fileName, 'generated_file_sha256' => $artifact->sha256()],
                default => null,
            };
        }

        // Factoring: the Assifact flow is the file sent to the factor.
        if ($batch->batch_type->isFactoring() && ! isset($update['generated_file_path']) && isset($update['assifact_xml_file_path'])) {
            $update['generated_file_path'] = $update['assifact_xml_file_path'];
            $update['generated_file_name'] = $artifacts[0]->fileName;
            $update['generated_file_sha256'] = $artifacts[0]->sha256();
        }

        if ($batch->status === BatchStatus::VALIDATED) {
            $update['status'] = BatchStatus::FILE_GENERATED->value;
        }

        $batch->fill($update)->save();

        return $artifacts;
    }

    /** The line with the end-to-end id and the QR reference of the stored item (they must not change when the file is generated again). */
    private function frozen(RemittanceLine $line, CollectionRemittanceItem $item): RemittanceLine
    {
        return new RemittanceLine(
            itemId: $line->itemId,
            endToEndId: $item->end_to_end_id,
            amount: $line->amount,
            dueDate: $line->dueDate,
            debtorName: $line->debtorName,
            debtorFiscalId: $line->debtorFiscalId,
            debtorIban: $item->debtor_iban ?? $line->debtorIban,
            invoiceReference: $line->invoiceReference,
            invoiceDate: $line->invoiceDate,
            debtorBic: $line->debtorBic,
            debtorStreet: $line->debtorStreet,
            debtorPostalCode: $line->debtorPostalCode,
            debtorCity: $line->debtorCity,
            debtorProvince: $line->debtorProvince,
            debtorCountry: $line->debtorCountry,
            debtorAbi: $item->debtor_abi ?? $line->debtorAbi,
            debtorCab: $item->debtor_cab ?? $line->debtorCab,
            mandateReference: $item->mandate_reference ?? $line->mandateReference,
            mandateSignedAt: $line->mandateSignedAt,
            sequenceType: $item->sequence_type ?? $line->sequenceType,
            scheme: $line->scheme,
            qrrReference: $item->qrr_reference ?? $line->qrrReference,
        );
    }
}
