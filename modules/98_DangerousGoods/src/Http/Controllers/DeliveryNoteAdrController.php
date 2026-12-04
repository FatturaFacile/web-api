<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\DangerousGoods\Application\Services\AdrComplianceService;
use Modules\DangerousGoods\Application\Services\AdrEquipmentService;
use Modules\DangerousGoods\Application\Services\AdrInstructionsService;
use Modules\DangerousGoods\Http\Controllers\Concerns\InteractsWithDangerousGoods;
use Modules\DangerousGoods\Http\Requests\AdrPrintRequest;
use Modules\DangerousGoods\Http\Requests\AssignTransportRequest;
use Modules\DangerousGoods\Http\Requests\SimulationRequest;
use Modules\DangerousGoods\Models\DeliveryNoteAdrSummary;
use OpenApi\Attributes as OA;

/**
 * ADR compliance of the delivery notes and of the drafts: live simulation, stored summary, driver and vehicle assignment and the ADR 5.4.3 instructions.
 */
final class DeliveryNoteAdrController extends Controller
{
    use ApiResponse;
    use InteractsWithDangerousGoods;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/adr/calculate-simulation', operationId: 'adrCalculateSimulation', summary: 'Real-time 1,000 point rule, tunnel code, mixed loading and driver / vehicle check of an order, delivery note draft or multi-drop tour', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'ADR evaluation')])]
    public function simulate(SimulationRequest $request, AdrComplianceService $compliance): JsonResponse
    {
        Gate::authorize('viewAny', DeliveryNoteAdrSummary::class);
        $data = $request->validated();

        return $this->successResponse(
            $compliance->simulate($data['items'], $data['driver_certificate_id'] ?? null, $data['vehicle_profile_id'] ?? null, $data['date'] ?? null, $data['language'] ?? null),
            $this->message('simulated'),
        );
    }

    #[OA\Get(path: '/api/v1/ddt/{id}/adr-summary', operationId: 'ddtAdrSummary', summary: 'ADR evaluation of a delivery note (points, categories, tunnel code, mixed loading, driver and vehicle) with the official ADR descriptions', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'ADR evaluation')])]
    public function summary(AdrPrintRequest $request, string $id, AdrComplianceService $compliance): JsonResponse
    {
        Gate::authorize('viewAny', DeliveryNoteAdrSummary::class);

        return $this->successResponse($compliance->forDeliveryNote($compliance->findNote($id), $request->validated('language')), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/ddt/{id}/adr-assignment', operationId: 'ddtAdrAssignment', summary: 'Assign the ADR driver certificate and the vehicle of a delivery note', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'ADR evaluation')])]
    public function assign(AssignTransportRequest $request, string $id, AdrComplianceService $compliance, AdrEquipmentService $equipment): JsonResponse
    {
        Gate::authorize('create', DeliveryNoteAdrSummary::class);
        $note = $compliance->findNote($id);
        $equipment->assign($note, $request->validated('driver_certificate_id'), $request->validated('vehicle_profile_id'));

        return $this->successResponse($compliance->forDeliveryNote($note), $this->message('assigned'));
    }

    #[OA\Get(path: '/api/v1/ddt/{id}/adr-instructions-pdf', operationId: 'ddtAdrInstructionsPdf', summary: 'Written instructions (ADR 5.4.3) of a delivery note in the language of the driver', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function instructions(AdrPrintRequest $request, string $id, AdrComplianceService $compliance, AdrInstructionsService $service): Response
    {
        Gate::authorize('viewAny', DeliveryNoteAdrSummary::class);
        $pdf = $service->instructionsPdf($compliance->findNote($id), $request->validated('language'));

        return response($pdf['content'], 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'attachment; filename="'.$pdf['filename'].'"',
        ]);
    }
}
