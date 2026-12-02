<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Resources\InstrumentCalibrationResource;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Services\InstrumentStatusService;
use OpenApi\Attributes as OA;

/**
 * Calibration status of the measuring instruments of the quality module.
 */
final class InstrumentStatusController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/instruments/calibration-status', operationId: 'qmcInstrumentsCalibrationStatus', summary: 'Instruments with calibrated, due_soon, overdue or out_of_service status and days to due', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated instruments')])]
    public function index(FilterRequest $request, InstrumentStatusService $service): JsonResponse
    {
        Gate::authorize('viewAny', Inspection::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage(50)), InstrumentCalibrationResource::class);
    }
}
