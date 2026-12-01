<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Contracts\Domain\Enums\LinkedModuleCode;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractLinkedRecord;
use Modules\Contracts\Services\ClmExternalModuleBridgeService;

final readonly class LinkContractToExternalModuleHandler
{
    public function __construct(private ClmExternalModuleBridgeService $bridge) {}

    public function handle(LinkContractToExternalModuleCommand $command): ?ContractLinkedRecord
    {
        return DB::transaction(function () use ($command): ?ContractLinkedRecord {
            $contract = ContractAgreement::query()->lockForUpdate()->findOrFail($command->contractId);

            if ($command->action === LinkContractToExternalModuleCommand::ACTION_DETACH) {
                $link = $contract->linkedRecords()->where('id', $command->linkId)->firstOrFail();
                $link->delete();
                $this->bridge->refreshConsumedContractValue($contract);

                return null;
            }

            $moduleCode = LinkedModuleCode::from((string) $command->moduleCode);
            $resolved = $this->bridge->resolveTarget(
                (string) $contract->tenant_id,
                $moduleCode,
                (string) $command->linkedEntityId,
            );

            $link = ContractLinkedRecord::query()->updateOrCreate(
                [
                    'tenant_id' => $contract->tenant_id,
                    'contract_id' => $contract->id,
                    'module_code' => $moduleCode->value,
                    'linked_entity_id' => $command->linkedEntityId,
                ],
                [
                    'linked_entity_type' => $resolved['entity_type'],
                    'external_reference' => $resolved['reference'],
                    'committed_amount' => $resolved['committed_amount'],
                    'consumed_amount' => $resolved['consumed_amount'],
                    'currency' => $resolved['currency'],
                    'sync_indexation' => $command->syncIndexation,
                    'last_synced_at' => now(),
                    'created_by' => $command->actorUserId,
                    'updated_by' => $command->actorUserId,
                ],
            );

            $this->bridge->refreshConsumedContractValue($contract);

            return $link;
        });
    }
}
