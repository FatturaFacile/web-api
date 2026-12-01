<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Carbon\CarbonImmutable;
use Enterprise\EventBus\Contracts\EventBusInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\ContractCategory;
use Modules\Contracts\Domain\Enums\CounterpartyType;
use Modules\Contracts\Domain\Enums\GoverningLaw;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\Contracts\Domain\Enums\RenewalType;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Domain\Support\ContractNumberGenerator;
use Modules\Contracts\Events\ContractAgreementDraftedEvent;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractAgreementClause;
use Modules\Contracts\Models\ContractClauseTemplate;
use Modules\Contracts\Services\ClmDmsBridgeService;

final readonly class DraftContractFromTemplateHandler
{
    public function __construct(
        private ClmDmsBridgeService $dmsBridge,
        private EventBusInterface $events,
    ) {}

    public function handle(DraftContractFromTemplateCommand $command): ContractAgreement
    {
        return DB::transaction(function () use ($command): ContractAgreement {
            $renewalType = RenewalType::from($command->renewalType);
            $effectiveDate = CarbonImmutable::parse($command->effectiveDate)->startOfDay();
            $initialEndDate = $command->initialEndDate !== null ? CarbonImmutable::parse($command->initialEndDate)->startOfDay() : null;

            if ($renewalType !== RenewalType::Perpetual && $initialEndDate !== null && $initialEndDate->lt($effectiveDate)) {
                throw ValidationException::withMessages([
                    'initial_end_date' => __('contracts.clm.end_date_before_effective'),
                ]);
            }

            $contractNumber = ($command->contractNumber !== null && trim($command->contractNumber) !== '')
                ? trim($command->contractNumber)
                : ContractNumberGenerator::nextForTenant($command->tenantId, $command->legalEntityId, $effectiveDate);

            $exists = ContractAgreement::withoutGlobalScopes()
                ->where('tenant_id', $command->tenantId)
                ->where('contract_number', $contractNumber)
                ->whereNull('deleted_at')
                ->exists();

            if ($exists) {
                throw ValidationException::withMessages([
                    'contract_number' => __('contracts.clm.contract_number_taken'),
                ]);
            }

            $lastValidCancellationDate = CancellationDeadlineCalculator::calculate(
                $initialEndDate,
                $command->terminationNoticeDays,
                $renewalType,
            );

            $contract = ContractAgreement::query()->create([
                'tenant_id' => $command->tenantId,
                'legal_entity_id' => $command->legalEntityId,
                'contract_number' => $contractNumber,
                'title' => $command->title,
                'description' => $command->description,
                'counterparty_type' => CounterpartyType::from($command->counterpartyType),
                'counterparty_id' => $command->counterpartyId,
                'counterparty_name' => $command->counterpartyName,
                'category' => ContractCategory::from($command->category),
                'effective_date' => $effectiveDate->toDateString(),
                'initial_end_date' => $initialEndDate?->toDateString(),
                'renewal_type' => $renewalType,
                'renewal_term_months' => $command->renewalTermMonths,
                'termination_notice_days' => $command->terminationNoticeDays,
                'last_valid_cancellation_date' => $lastValidCancellationDate?->toDateString(),
                'total_contract_value' => number_format((float) $command->totalContractValue, 4, '.', ''),
                'consumed_contract_value' => '0.0000',
                'currency' => strtoupper($command->currency),
                'indexation_rule' => IndexationRule::from($command->indexationRule),
                'indexation_percentage' => $command->indexationPercentage !== null
                    ? number_format((float) $command->indexationPercentage, 4, '.', '')
                    : null,
                'next_indexation_date' => $command->nextIndexationDate,
                'status' => ContractAgreementStatus::Draft,
                'requires_double_signature_art_1341' => $command->requiresDoubleSignatureArt1341,
                'governing_law' => GoverningLaw::from($command->governingLaw),
                'owner_user_id' => $command->ownerUserId ?? $command->actorUserId,
                'current_version_number' => 1,
                'metadata' => $command->metadata,
                'created_by' => $command->actorUserId,
            ]);

            $sortOrder = 1;
            $hasOnerousClause = $command->requiresDoubleSignatureArt1341;

            if ($command->clauseTemplateIds !== []) {
                $templates = ContractClauseTemplate::query()
                    ->whereIn('id', $command->clauseTemplateIds)
                    ->orderBy('sort_order')
                    ->get();

                foreach ($templates as $template) {
                    $isOnerous = (bool) $template->is_onerous_art_1341;
                    if ($isOnerous) {
                        $hasOnerousClause = true;
                    }

                    ContractAgreementClause::query()->create([
                        'tenant_id' => $command->tenantId,
                        'contract_id' => $contract->id,
                        'clause_template_id' => $template->id,
                        'clause_code' => $template->code,
                        'category' => $template->category,
                        'title' => $template->localizedTitle($command->locale),
                        'body' => $template->localizedBody($command->locale),
                        'is_onerous_art_1341' => $isOnerous,
                        'is_custom_override' => false,
                        'clause_version' => (int) $template->version,
                        'sort_order' => $sortOrder++,
                        'created_by' => $command->actorUserId,
                    ]);
                }
            }

            foreach ($command->customClauses as $custom) {
                $isOnerous = (bool) ($custom['is_onerous_art_1341'] ?? false);
                if ($isOnerous) {
                    $hasOnerousClause = true;
                }

                ContractAgreementClause::query()->create([
                    'tenant_id' => $command->tenantId,
                    'contract_id' => $contract->id,
                    'clause_template_id' => null,
                    'clause_code' => $custom['clause_code'] ?? ('CUSTOM-'.$sortOrder),
                    'category' => ClauseCategory::from($custom['category']),
                    'title' => $custom['title'],
                    'body' => $custom['body'],
                    'is_onerous_art_1341' => $isOnerous,
                    'is_custom_override' => true,
                    'clause_version' => 1,
                    'sort_order' => $sortOrder++,
                    'created_by' => $command->actorUserId,
                ]);
            }

            if ($hasOnerousClause && ! $contract->requires_double_signature_art_1341) {
                $contract->update(['requires_double_signature_art_1341' => true]);
            }

            $this->dmsBridge->recordVersionSnapshot(
                $contract,
                'Initial draft created from template',
                ['action' => 'draft_created'],
                null,
                $command->actorUserId,
            );

            $this->events->publishAndDispatch(new ContractAgreementDraftedEvent(
                contractId: $contract->id,
                contractNumber: $contract->contract_number,
                title: $contract->title,
                requiresDoubleSignatureArt1341: (bool) $contract->requires_double_signature_art_1341,
                lastValidCancellationDate: $contract->last_valid_cancellation_date?->toDateString(),
                tenantId: $command->tenantId,
            ));

            return $contract->fresh(['clauses', 'versions', 'obligations', 'linkedRecords', 'signatureWorkflows']);
        });
    }
}
