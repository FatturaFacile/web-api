<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\ItalianVat\Models\VatSection;
use Modules\ItalianVat\Services\VatRegisterService;
use Modules\ItalianVat\Services\VatSectionService;
use Modules\MultiBranch\Application\Commands\AllocateChronologicalBranchDocumentNumberCommand;
use Modules\MultiBranch\Application\Commands\IssueArt36InternalTransferInvoiceCommand;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\Art36InternalTransfer;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

/**
 * Issues and books the internal transfer invoice between two separate VAT activities (Art. 36 co. 5 DPR 633/72, TD27): the number comes from the dedicated
 * sectional sequence of the transferring activity, the output VAT is registered in the sales register of the transferring activity and the input VAT in the
 * purchases register of the receiving one, deductible at that activity's pro-rata. The two lines are internal: they are not external revenue.
 */
final class IssueArt36InternalTransferInvoiceHandler
{
    public function __construct(
        private readonly AllocateChronologicalBranchDocumentNumberHandler $allocator,
        private readonly VatRegisterService $register,
        private readonly VatSectionService $sections,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @throws MultiBranchRuleViolation
     */
    public function handle(IssueArt36InternalTransferInvoiceCommand $command): Art36InternalTransfer
    {
        $tenant = $this->tenantContext->getTenant();
        $tenantId = (string) $this->tenantContext->getTenantId();

        if (FiscalJurisdiction::fromCountry($tenant?->country) !== FiscalJurisdiction::It) {
            throw MultiBranchRuleViolation::because('art36_not_applicable_ch', [], 422);
        }

        if ($command->fromActivityId === $command->toActivityId) {
            throw MultiBranchRuleViolation::because('art36_same_activity', [], 422);
        }

        if ($command->taxableAmount <= 0) {
            throw MultiBranchRuleViolation::because('amount_invalid', [], 422);
        }

        if ($command->vatRate <= 0 || $command->vatRate > 100) {
            throw MultiBranchRuleViolation::because('vat_rate_invalid', [], 422);
        }

        $from = SeparateVatActivityArt36::query()->find($command->fromActivityId);
        $to = SeparateVatActivityArt36::query()->find($command->toActivityId);

        if ($from === null || $to === null) {
            throw MultiBranchRuleViolation::because('art36_activity_not_found', [], 404);
        }

        if (! $from->is_active || ! $to->is_active) {
            throw MultiBranchRuleViolation::because('art36_activity_inactive', [], 409);
        }

        $branch = $this->branchOf($command, $from);

        return DB::transaction(function () use ($command, $from, $to, $branch, $tenantId): Art36InternalTransfer {
            $number = $this->allocator->handle(new AllocateChronologicalBranchDocumentNumberCommand(
                documentDate: $command->transferDate,
                branchId: (string) $branch->id,
                documentType: SequenceDocumentType::InternalTransferInvoice->value,
                fiscalYear: (int) substr($command->transferDate, 0, 4),
                activityId: (string) $from->id,
                userId: $command->userId,
            ));

            $taxable = round($command->taxableAmount, 2);
            $vat = round($taxable * $command->vatRate / 100, 2);
            $percentage = round(max(0.0, min(100.0, $to->pro_rata_deduction_pct)), 2);
            $deductible = round($vat * $percentage / 100, 2);
            $transferId = (string) Str::uuid7();
            $sales = $this->section($tenantId, VatSectionService::SALES, 'self_invoice');
            $purchases = $this->section($tenantId, VatSectionService::PURCHASES, 'ordinary');

            $shared = [
                'entry_date' => $command->transferDate,
                'document_date' => $command->transferDate,
                'document_number' => $number->formattedNumber,
                'document_type_code' => $number->documentTypeCode ?? 'TD27',
                'taxable_amount' => $taxable,
                'vat_rate' => $command->vatRate,
                'vat_amount' => $vat,
                'source_type' => 'art36_transfer',
                'source_id' => $transferId,
                'branch_id' => (string) $branch->id,
                'notes' => $command->description,
            ];

            $output = $this->register->record($tenantId, $command->userId, $shared + [
                'section_id' => (string) $sales->id,
                'document_kind' => 'self_invoice',
                'counterparty_name' => $to->description,
                'separate_vat_activity_art36_id' => (string) $from->id,
            ]);

            $input = $this->register->record($tenantId, $command->userId, $shared + [
                'section_id' => (string) $purchases->id,
                'document_kind' => 'ordinary',
                'counterparty_name' => $from->description,
                'deduction_percentage' => $percentage,
                'non_deductible_reason' => 'pro_rata',
                'separate_vat_activity_art36_id' => (string) $to->id,
            ]);

            return Art36InternalTransfer::create([
                'id' => $transferId,
                'tenant_id' => $tenantId,
                'from_activity_id' => (string) $from->id,
                'to_activity_id' => (string) $to->id,
                'branch_id' => (string) $branch->id,
                'sequence_id' => $number->sequenceId,
                'document_number' => $number->formattedNumber,
                'transfer_date' => $command->transferDate,
                'description' => $command->description,
                'taxable_amount' => $taxable,
                'vat_rate' => $command->vatRate,
                'vat_amount' => $vat,
                'deduction_percentage' => $percentage,
                'deductible_vat' => $deductible,
                'sales_register_entry_id' => (string) $output->id,
                'purchase_register_entry_id' => (string) $input->id,
                'created_by' => $command->userId,
            ]);
        });
    }

    private function branchOf(IssueArt36InternalTransferInvoiceCommand $command, SeparateVatActivityArt36 $from): CompanyBranchLocation
    {
        $query = CompanyBranchLocation::query()->where('is_active', true);

        $branch = $command->branchId !== null
            ? $query->whereKey($command->branchId)->first()
            : $query->where('separate_vat_activity_art36_id', $from->id)->orderByDesc('is_headquarters')->orderBy('branch_code')->first();

        if ($branch === null) {
            throw MultiBranchRuleViolation::because('branch_required_for_transfer', [], 422);
        }

        return $branch;
    }

    private function section(string $tenantId, string $registerType, string $kind): VatSection
    {
        $section = $this->sections->list($tenantId, $registerType)->first(static fn (VatSection $row): bool => $row->is_active && $row->document_kind === $kind)
            ?? $this->sections->list($tenantId, $registerType)->first(static fn (VatSection $row): bool => $row->is_active);

        if ($section === null) {
            throw MultiBranchRuleViolation::because('vat_section_missing', [], 422);
        }

        return $section;
    }
}
