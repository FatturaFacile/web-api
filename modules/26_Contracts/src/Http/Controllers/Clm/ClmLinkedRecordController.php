<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Controllers\Clm;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Contracts\Application\Commands\LinkContractToExternalModuleCommand;
use Modules\Contracts\Application\Commands\LinkContractToExternalModuleHandler;
use Modules\Contracts\Http\Requests\Clm\AttachClmLinkedRecordRequest;
use Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource;
use Modules\Contracts\Models\ContractAgreement;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

final class ClmLinkedRecordController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly LinkContractToExternalModuleHandler $handler) {}

    #[OA\Post(
        path: '/api/v1/clm/contracts/{id}/links',
        operationId: 'attachClmLinkedRecord',
        summary: 'Link a Mod 039/049/015/022 record to a CLM contract',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 201, description: 'External record linked')]
    )]
    public function store(AttachClmLinkedRecordRequest $request, string $id): JsonResponse
    {
        $contract = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $contract);
        $data = $request->validated();

        $link = $this->handler->handle(new LinkContractToExternalModuleCommand(
            action: LinkContractToExternalModuleCommand::ACTION_ATTACH,
            contractId: $id,
            moduleCode: (string) $data['module_code'],
            linkedEntityId: (string) $data['linked_entity_id'],
            syncIndexation: (bool) ($data['sync_indexation'] ?? true),
            actorUserId: (string) $request->user()?->id,
        ));

        return $this->successResponse(new ClmLinkedRecordResource($link), 'External record linked', Response::HTTP_CREATED);
    }

    #[OA\Delete(
        path: '/api/v1/clm/contracts/{id}/links/{linkId}',
        operationId: 'detachClmLinkedRecord',
        summary: 'Detach an external module link from a CLM contract',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['CLM (Mod 098)'],
        responses: [new OA\Response(response: 200, description: 'External record detached')]
    )]
    public function destroy(string $id, string $linkId): JsonResponse
    {
        $contract = ContractAgreement::query()->findOrFail($id);
        $this->authorize('update', $contract);

        $this->handler->handle(new LinkContractToExternalModuleCommand(
            action: LinkContractToExternalModuleCommand::ACTION_DETACH,
            contractId: $id,
            linkId: $linkId,
        ));

        return $this->successResponse(null, 'External record detached');
    }
}
