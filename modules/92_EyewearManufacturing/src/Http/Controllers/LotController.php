<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Commands\ExplodeEyewearParametricBomAndLaunchLotCommand;
use Modules\EyewearManufacturing\Application\Commands\TransferSubcontractStageCommand;
use Modules\EyewearManufacturing\Application\Handlers\LaserExportHandler;
use Modules\EyewearManufacturing\Application\Handlers\LotHandler;
use Modules\EyewearManufacturing\Application\Queries\ExportLaserMarkingJobQuery;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Application\Services\DocumentRenderer;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\LaunchLotRequest;
use Modules\EyewearManufacturing\Http\Requests\TransferStageRequest;
use Modules\EyewearManufacturing\Http\Resources\LotStageResource;
use Modules\EyewearManufacturing\Http\Resources\ProductionLotResource;
use Modules\EyewearManufacturing\Http\Resources\StageTransferResource;
use Modules\EyewearManufacturing\Models\ProductionLot;
use OpenApi\Attributes as OA;

/**
 * Production lots through the chained subcontracting stages: bill of materials explosion, launch, hand over between workshops with the
 * triangulation delivery note, and the laser engraving job.
 */
final class LotController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/lots', operationId: 'eyewearLotsIndex', summary: 'Production lots with their stages (filter by status, model, search)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Lots')])]
    public function index(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ProductionLot::class);

        return $this->paged($queries->lots($this->filters(), $this->perPage()), ProductionLotResource::class);
    }

    #[OA\Post(path: '/api/v1/eyewear/lots/explode', operationId: 'eyewearLotsExplode', summary: 'Explode the parametric bill of materials for a quantity (dry run: requirements, shortfalls, scrap adjusted start quantity, ETA)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Requirements')])]
    public function explode(LaunchLotRequest $request, LotHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', ProductionLot::class);
        $result = $handler->explodeAndLaunch(ExplodeEyewearParametricBomAndLaunchLotCommand::fromArray($request->validated() + ['launch' => false], $this->userId()));

        return $this->successResponse($result, $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eyewear/lots', operationId: 'eyewearLotsStore', summary: 'Explode the bill of materials, check the raw material stock and launch the production lot', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Lot')])]
    public function store(LaunchLotRequest $request, LotHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('create', ProductionLot::class);
        $result = $handler->explodeAndLaunch(ExplodeEyewearParametricBomAndLaunchLotCommand::fromArray($request->validated() + ['launch' => true], $this->userId()));

        return $this->createdResponse(new ProductionLotResource($queries->lot((string) $result['lot']?->id)), $this->message('lot_launched'));
    }

    #[OA\Get(path: '/api/v1/eyewear/lots/{id}', operationId: 'eyewearLotsShow', summary: 'One lot with its stages, workshops and transfers', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Lot')])]
    public function show(string $id, EyewearQueries $queries): JsonResponse
    {
        $lot = $queries->lot($id);
        Gate::authorize('view', $lot);

        return $this->successResponse(new ProductionLotResource($lot), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eyewear/lots/{id}/transfer', operationId: 'eyewearLotsTransfer', summary: 'Complete a stage and hand the frames to the next workshop (triangulation delivery note, scrap)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Transfer')])]
    public function transfer(TransferStageRequest $request, string $id, LotHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->lot($id));
        $result = $handler->transfer(TransferSubcontractStageCommand::fromArray(['lot_id' => $id] + $request->validated(), $this->userId()));

        return $this->successResponse([
            'transfer' => new StageTransferResource($result['transfer']),
            'stage' => new LotStageResource($result['stage']),
            'next_stage' => $result['next_stage'] === null ? null : new LotStageResource($result['next_stage']),
            'lot' => new ProductionLotResource($queries->lot($id)),
            'over_scrap' => $result['over_scrap'],
        ], $this->message('stage_transferred'));
    }

    #[OA\Get(path: '/api/v1/eyewear/lots/{id}/laser-export', operationId: 'eyewearLotsLaserExport', summary: 'Laser engraving job of the lot (CSV, JSON or XML with ?format=)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function laserExport(Request $request, string $id, LaserExportHandler $handler, EyewearQueries $queries): Response
    {
        Gate::authorize('view', $queries->lot($id));
        $file = $handler->handle(ExportLaserMarkingJobQuery::fromArray(['lot_id' => $id, 'format' => $request->query('format', 'CSV')]));

        return response($file['content'], 200, ['Content-Type' => $file['content_type'], 'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"']);
    }

    #[OA\Get(path: '/api/v1/eyewear/transfers/{id}/ddt', operationId: 'eyewearTransfersDdt', summary: 'Delivery note (DDT) of a transfer as PDF (or HTML with ?format=html)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'PDF')])]
    public function ddt(Request $request, string $id, EyewearQueries $queries, DocumentRenderer $renderer): Response
    {
        $transfer = $queries->transfer($id);
        Gate::authorize('view', $transfer);
        $locale = app()->getLocale();

        if ($request->query('format') === 'html') {
            return response($renderer->transferHtml($transfer, $locale), 200, ['Content-Type' => 'text/html; charset=utf-8']);
        }

        return response($renderer->transferPdf($transfer, $locale), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.($transfer->ddt_number ?? $transfer->id).'.pdf"']);
    }
}
