<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\OutpatientSurgeryClinic\Application\Commands\AdministerDrugCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\CompleteChecklistPhaseCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\LogImplantCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\AdministerDrugHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\CompleteChecklistPhaseHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\LogImplantHandler;
use Modules\OutpatientSurgeryClinic\Application\Queries\ClinicQueries;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Http\Controllers\Concerns\InteractsWithClinic;
use Modules\OutpatientSurgeryClinic\Http\Requests\AdministerDrugRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\CompleteChecklistRequest;
use Modules\OutpatientSurgeryClinic\Http\Requests\LogImplantRequest;
use Modules\OutpatientSurgeryClinic\Http\Resources\ChecklistResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\DrugAdministrationResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\ImplantLogResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource;
use Modules\OutpatientSurgeryClinic\Models\ImplantableProsthesisLog;
use Modules\OutpatientSurgeryClinic\Models\SurgicalDrugAdministration;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;
use OpenApi\Attributes as OA;

/**
 * Operative registry: the WHO Surgical Safety Checklist, the implanted devices (UDI), the drug administrations and the narcotics register.
 */
final class SafetyController extends Controller
{
    use ApiResponse;
    use InteractsWithClinic;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/surgery-clinic/procedures/{id}/checklists', operationId: 'surgeryClinicChecklistsIndex', summary: 'The three WHO checklists (Sign-In, Time-Out, Sign-Out) of a procedure; the read is audited', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Checklists')])]
    public function checklists(string $id, ProcedureFinder $finder, ClinicalAuditTrail $audit): JsonResponse
    {
        $procedure = $finder->find($id);
        Gate::authorize('view', $procedure);

        $checklists = WhoSafetyChecklist::query()->where('surgical_procedure_id', $id)->get()->sortBy(static fn (WhoSafetyChecklist $checklist): int => array_search($checklist->phase->value, ['sign_in', 'time_out', 'sign_out'], true))->values();
        $audit->viewed($procedure, ['view' => 'who_checklists']);

        return $this->successResponse(ChecklistResource::collection($checklists), $this->message('checklist_loaded'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/checklists/{phase}/complete', operationId: 'surgeryClinicChecklistsComplete', summary: 'Sign a phase of the WHO checklist (all mandatory items must be ticked)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Procedure')])]
    public function complete(CompleteChecklistRequest $request, string $id, string $phase, ProcedureFinder $finder, CompleteChecklistPhaseHandler $handler, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $handler->handle(new CompleteChecklistPhaseCommand($id, $phase, $request->validated('items'), $this->userId()));

        return $this->successResponse(new ProcedureResource($queries->procedure($id)), $this->message('checklist_completed'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/procedures/{id}/implants', operationId: 'surgeryClinicImplantsIndex', summary: 'Implanted devices of a procedure', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Implants')])]
    public function implants(string $id, ProcedureFinder $finder, ClinicalAuditTrail $audit): JsonResponse
    {
        $procedure = $finder->find($id);
        Gate::authorize('view', $procedure);
        $audit->viewed($procedure, ['view' => 'implants']);

        return $this->successResponse(ImplantLogResource::collection(ImplantableProsthesisLog::query()->where('surgical_procedure_id', $id)->orderBy('implanted_at')->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/implants', operationId: 'surgeryClinicImplantsStore', summary: 'Log an implanted device from its scanned UDI barcode and deduct the stock', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Implant')])]
    public function logImplant(LogImplantRequest $request, string $id, ProcedureFinder $finder, LogImplantHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        $data = $request->validated();
        $log = $handler->handle(new LogImplantCommand($id, (string) $data['udi_barcode'], (int) ($data['quantity'] ?? 1), $data['device_name'] ?? null, $data['manufacturer'] ?? null, $this->userId()));

        return $this->createdResponse(new ImplantLogResource($log), $this->message('implant_logged'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/procedures/{id}/drugs', operationId: 'surgeryClinicDrugsIndex', summary: 'Drug administrations of a procedure', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Drugs')])]
    public function drugs(string $id, ProcedureFinder $finder, ClinicalAuditTrail $audit): JsonResponse
    {
        $procedure = $finder->find($id);
        Gate::authorize('view', $procedure);
        $audit->viewed($procedure, ['view' => 'drug_administrations']);

        return $this->successResponse(DrugAdministrationResource::collection(SurgicalDrugAdministration::query()->with(['administeredBy', 'witness'])->where('surgical_procedure_id', $id)->orderBy('administered_at')->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/drugs', operationId: 'surgeryClinicDrugsStore', summary: 'Record a drug administration (a narcotic needs a witness and gets a register number)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Drug')])]
    public function administer(AdministerDrugRequest $request, string $id, ProcedureFinder $finder, AdministerDrugHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        return $this->createdResponse(new DrugAdministrationResource($handler->handle(new AdministerDrugCommand($id, $request->validated()))->load(['administeredBy', 'witness'])), $this->message('drug_logged'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/narcotics-register', operationId: 'surgeryClinicNarcoticsRegister', summary: 'Narcotics register of the clinic (gapless numbers, witness); the read is audited', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Register')])]
    public function register(Request $request, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        $from = $request->query('from');
        $to = $request->query('to');

        return $this->successResponse(DrugAdministrationResource::collection($queries->narcoticRegister(is_string($from) ? $from : null, is_string($to) ? $to : null)), $this->message('listed'));
    }
}
