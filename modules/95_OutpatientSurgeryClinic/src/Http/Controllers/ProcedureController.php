<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\OutpatientSurgeryClinic\Application\Commands\AdvanceProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\CancelProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\RecordCountsCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\RescheduleProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\SaveAnesthesiaRecordCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\ScheduleProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\AdvanceProcedureHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\CancelProcedureHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\RecordCountsHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\RescheduleProcedureHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\SaveAnesthesiaRecordHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\ScheduleProcedureHandler;
use Modules\OutpatientSurgeryClinic\Application\Queries\ClinicQueries;
use Modules\OutpatientSurgeryClinic\Application\Services\BookingPlanner;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Http\Controllers\Concerns\InteractsWithClinic;
use Modules\OutpatientSurgeryClinic\Http\Requests\AdvanceProcedureRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\AnesthesiaRecordRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\AvailabilityPreviewRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\CancelProcedureRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\RecordCountsRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\RescheduleProcedureRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\ScheduleProcedureRequest;
use Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use OpenApi\Attributes as OA;

/**
 * Surgical procedures: integrated booking, availability preview, move, cancel, the gated states, the counts and the anaesthesia chart.
 */
final class ProcedureController extends Controller
{
    use ApiResponse;
    use InteractsWithClinic;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/surgery-clinic/procedures', operationId: 'surgeryClinicProceduresIndex', summary: 'Surgical procedures with the team, rooms and kit', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedures')])]
    public function index(Request $request, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        return $this->paged($queries->procedures($request->query(), $this->perPage()), ProcedureResource::class);
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures', operationId: 'surgeryClinicProceduresStore', summary: 'Book a procedure: operating room, recovery bed, team and sterile kit in one booking', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Procedure')])]
    public function store(ScheduleProcedureRequest $request, ScheduleProcedureHandler $handler, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('create', SurgicalProcedure::class);

        $procedure = $handler->handle(new ScheduleProcedureCommand($request->validated(), $this->userId()));

        return $this->createdResponse(new ProcedureResource($queries->procedure((string) $procedure->id)), $this->message('procedure_scheduled'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/availability', operationId: 'surgeryClinicProceduresAvailability', summary: 'Check the availability of room, bed, team and kit for a booking without saving it', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Availability')])]
    public function availability(AvailabilityPreviewRequest $request, BookingPlanner $planner): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        return $this->successResponse($planner->preview($request->validated(), $request->input('ignore_procedure_id')), $this->message('availability_checked'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/procedures/{id}', operationId: 'surgeryClinicProceduresShow', summary: 'A procedure with its checklists, implants, drugs, claims and fee splits (the read is audited)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function show(string $id, ClinicQueries $queries): JsonResponse
    {
        $procedure = $queries->procedure($id);
        Gate::authorize('view', $procedure);

        return $this->successResponse(new ProcedureResource($procedure), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/surgery-clinic/procedures/{id}', operationId: 'surgeryClinicProceduresUpdate', summary: 'Move a booking that has not started', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function update(RescheduleProcedureRequest $request, string $id, ProcedureFinder $finder, RescheduleProcedureHandler $handler, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $handler->handle(new RescheduleProcedureCommand($id, $request->validated()));

        return $this->successResponse(new ProcedureResource($queries->procedure($id)), $this->message('procedure_rescheduled'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/cancel', operationId: 'surgeryClinicProceduresCancel', summary: 'Cancel a procedure before the incision', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function cancel(CancelProcedureRequest $request, string $id, ProcedureFinder $finder, CancelProcedureHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        return $this->successResponse(new ProcedureResource($handler->handle(new CancelProcedureCommand($id, $request->validated('reason')))), $this->message('procedure_cancelled'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/advance', operationId: 'surgeryClinicProceduresAdvance', summary: 'Check-in, skin incision or closure of a procedure (gated by the WHO checklist and the counts)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function advance(AdvanceProcedureRequest $request, string $id, ProcedureFinder $finder, AdvanceProcedureHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        return $this->successResponse(new ProcedureResource($handler->handle(new AdvanceProcedureCommand($id, (string) $request->validated('target')))), $this->message('procedure_advanced'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/counts', operationId: 'surgeryClinicProceduresCounts', summary: 'Record and reconcile the gauze and instrument counts', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function counts(RecordCountsRequest $request, string $id, ProcedureFinder $finder, RecordCountsHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $data = $request->validated();

        return $this->successResponse(new ProcedureResource($handler->handle(new RecordCountsCommand($id, (string) $data['stage'], (int) $data['gauze_count'], (int) $data['instrument_count']))), $this->message('counts_recorded'));
    }

    #[OA\Put(path: '/api/v1/surgery-clinic/procedures/{id}/anesthesia', operationId: 'surgeryClinicProceduresAnesthesia', summary: 'Save the digital anaesthesia chart', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function anesthesia(AnesthesiaRecordRequest $request, string $id, ProcedureFinder $finder, SaveAnesthesiaRecordHandler $handler, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $handler->handle(new SaveAnesthesiaRecordCommand($id, $request->validated()));

        return $this->successResponse(new ProcedureResource($queries->procedure($id)), $this->message('anesthesia_saved'));
    }
}
