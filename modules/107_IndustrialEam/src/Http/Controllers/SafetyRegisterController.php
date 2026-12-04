<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response as HttpResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialEam\Application\Services\RegisterReportService;
use Modules\IndustrialEam\Application\Services\SafetyRegisterService;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Http\Controllers\Concerns\InteractsWithEam;
use Modules\IndustrialEam\Http\Requests\DueInspectionsRequest;
use Modules\IndustrialEam\Http\Requests\ListFilterRequest;
use Modules\IndustrialEam\Http\Requests\RecordInspectionRequest;
use Modules\IndustrialEam\Http\Requests\RegisterExportRequest;
use Modules\IndustrialEam\Http\Requests\SaveScheduleRequest;
use Modules\IndustrialEam\Http\Resources\RegisterEntryResource;
use Modules\IndustrialEam\Http\Resources\ScheduleResource;
use Modules\IndustrialEam\Models\EamInspectionSchedule;
use Modules\IndustrialEam\Models\EamRegisterEntry;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The statutory safety register (SUVA / EKAS, D.Lgs. 81/08 Art. 71): signed entries, inspections coming due, the schedules and the inspection ready export.
 */
final class SafetyRegisterController extends Controller
{
    use ApiResponse;
    use InteractsWithEam;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eam/safety-register', operationId: 'eamRegisterIndex', summary: 'Signed entries of the safety register (filters: jurisdiction, asset, outcome, period)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Entries')])]
    public function index(ListFilterRequest $request, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamRegisterEntry::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), RegisterEntryResource::class);
    }

    #[OA\Get(path: '/api/v1/eam/safety-register/due', operationId: 'eamRegisterDue', summary: 'Statutory inspections: overdue, due soon and ok, with the compliance findings', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Schedules')])]
    public function due(DueInspectionsRequest $request, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamInspectionSchedule::class);

        $jurisdiction = $request->validated('jurisdiction');

        return $this->successResponse(
            ScheduleResource::collection($service->due($jurisdiction !== null ? Jurisdiction::from((string) $jurisdiction) : null, $request->validated('days') !== null ? (int) $request->validated('days') : null)),
            $this->message('loaded'),
        );
    }

    #[OA\Post(path: '/api/v1/eam/safety-register/inspections', operationId: 'eamRegisterInspection', summary: 'Write an inspection into the register by hand', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Entry')])]
    public function inspection(RecordInspectionRequest $request, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('create', EamRegisterEntry::class);

        return $this->successResponse(new RegisterEntryResource($service->recordInspection($request->validated(), $this->userId())), $this->message('inspection_recorded'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/eam/safety-register/export', operationId: 'eamRegisterExport', summary: 'Inspection ready export of the register: printable PDF or JSON', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'PDF or JSON')])]
    public function export(RegisterExportRequest $request, RegisterReportService $reports): JsonResponse|HttpResponse
    {
        Gate::authorize('viewAny', EamRegisterEntry::class);

        $data = $request->validated();
        $jurisdiction = Jurisdiction::from((string) $data['jurisdiction']);

        if (($data['format'] ?? 'pdf') === 'json') {
            return $this->successResponse($reports->report($jurisdiction, $data['from'] ?? null, $data['to'] ?? null, $this->locale()), $this->message('loaded'));
        }

        $pdf = $reports->pdf($jurisdiction, $data['from'] ?? null, $data['to'] ?? null, $this->locale());

        return response($pdf['content'], Response::HTTP_OK, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'attachment; filename="'.$pdf['filename'].'"',
        ]);
    }

    #[OA\Get(path: '/api/v1/eam/safety-register/schedules', operationId: 'eamSchedulesIndex', summary: 'Statutory inspection schedules', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Schedules')])]
    public function schedules(DueInspectionsRequest $request, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamInspectionSchedule::class);

        $jurisdiction = $request->validated('jurisdiction');

        return $this->successResponse(ScheduleResource::collection($service->due($jurisdiction !== null ? Jurisdiction::from((string) $jurisdiction) : null)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/eam/safety-register/schedules', operationId: 'eamSchedulesStore', summary: 'Create a statutory inspection schedule', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Schedule')])]
    public function storeSchedule(SaveScheduleRequest $request, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('create', EamInspectionSchedule::class);

        return $this->successResponse(new ScheduleResource($service->createSchedule($request->validated(), $this->userId())), $this->message('schedule_saved'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/eam/safety-register/schedules/{id}', operationId: 'eamSchedulesUpdate', summary: 'Change a statutory inspection schedule', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function updateSchedule(string $id, SaveScheduleRequest $request, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('update', $service->findSchedule($id));

        return $this->successResponse(new ScheduleResource($service->updateSchedule($id, $request->validated(), $this->userId())), $this->message('schedule_saved'));
    }

    #[OA\Delete(path: '/api/v1/eam/safety-register/schedules/{id}', operationId: 'eamSchedulesDestroy', summary: 'Delete a statutory inspection schedule', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroySchedule(string $id, SafetyRegisterService $service): JsonResponse
    {
        Gate::authorize('delete', $service->findSchedule($id));
        $service->deleteSchedule($id);

        return $this->successResponse(null, $this->message('schedule_deleted'));
    }
}
