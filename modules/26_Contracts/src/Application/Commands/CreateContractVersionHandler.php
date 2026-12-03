<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractVersion;
use Modules\Contracts\Services\ClmDmsBridgeService;

final readonly class CreateContractVersionHandler
{
    public function __construct(private ClmDmsBridgeService $dmsBridge) {}

    public function handle(CreateContractVersionCommand $command): ContractVersion
    {
        return DB::transaction(function () use ($command): ContractVersion {
            $contract = ContractAgreement::query()->lockForUpdate()->findOrFail($command->contractId);

            return $this->dmsBridge->recordVersionSnapshot(
                $contract,
                $command->changeSummary,
                $command->diffPayload,
                $command->documentFileId,
                $command->actorUserId,
            );
        });
    }
}
