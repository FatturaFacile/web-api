<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\OutpatientSurgeryClinic\Application\Commands\CalculateFeeSplitCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\ReconcileFeesCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\SettleDoctorFeesCommand;
use Modules\OutpatientSurgeryClinic\Application\Handlers\CalculateFeeSplitHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\ReconcileFeesHandler;
use Modules\OutpatientSurgeryClinic\Application\Handlers\SettleDoctorFeesHandler;
use Modules\OutpatientSurgeryClinic\Application\Queries\ClinicQueries;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Http\Controllers\Concerns\InteractsWithClinic;
use Modules\OutpatientSurgeryClinic\Http\Requests\ActionRequest;
use Modules\OutpatientSurgeryClinic\Http\Resources\FeeSplitResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\ProcedureResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\SettlementResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;
use OpenApi\Attributes as OA;

/**
 * Medical team fee splitting: calculation from the rules, reconciliation with the cash received, settlement of the collected fees and the overview.
 */
final class FeeController extends Controller
{
    use ApiResponse;
    use InteractsWithClinic;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/surgery-clinic/fees/splits', operationId: 'surgeryClinicFeeSplitsIndex', summary: 'Fee shares with their payment reconciliation status; the read is audited', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Shares')])]
    public function index(Request $request, ClinicQueries $queries, ClinicalAuditTrail $audit): JsonResponse
    {
        Gate::authorize('viewAny', DoctorFeeSplit::class);

        $page = $queries->feeSplits($request->query(), $this->perPage());

        if ($page->items() !== []) {
            $audit->viewed($page->items()[0], ['view' => 'fee_splits', 'rows' => count($page->items())]);
        }

        return $this->paged($page, FeeSplitResource::class);
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/fees/overview', operationId: 'surgeryClinicFeeOverview', summary: 'Accrued, collected, paid out and payable fees by party', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Overview')])]
    public function overview(ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', DoctorFeeSplit::class);

        return $this->successResponse($queries->feeOverview(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/procedures/{id}/fees/calculate', operationId: 'surgeryClinicFeesCalculate', summary: 'Calculate the fee split of the surgical team of a procedure', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Shares')])]
    public function calculate(ActionRequest $request, string $id, ProcedureFinder $finder, CalculateFeeSplitHandler $handler): JsonResponse
    {
        Gate::authorize('update', $finder->find($id));

        return $this->createdResponse(FeeSplitResource::collection($handler->handle(new CalculateFeeSplitCommand($id))), $this->message('fees_calculated'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/fees/reconcile', operationId: 'surgeryClinicFeesReconcile', summary: 'Reconcile the accrued fees with the invoice payments received', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Reconciled')])]
    public function reconcile(ActionRequest $request, ReconcileFeesHandler $handler): JsonResponse
    {
        Gate::authorize('create', DoctorFeeSplit::class);

        return $this->successResponse(['changed' => $handler->handle(new ReconcileFeesCommand(null))], $this->message('fees_reconciled'));
    }

    #[OA\Post(path: '/api/v1/surgery-clinic/fees/settle/{staffId}', operationId: 'surgeryClinicFeesSettle', summary: 'Settle the collected fees of a doctor in one statement', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 201, description: 'Statement')])]
    public function settle(ActionRequest $request, string $staffId, SettleDoctorFeesHandler $handler): JsonResponse
    {
        Gate::authorize('create', DoctorFeeSplit::class);

        return $this->createdResponse(new SettlementResource($handler->handle(new SettleDoctorFeesCommand($staffId, $this->userId()))), $this->message('fees_settled'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/fees/settlements', operationId: 'surgeryClinicFeeSettlements', summary: 'Payout statements of the doctors', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Statements')])]
    public function settlements(Request $request, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', DoctorFeeSplit::class);

        $staff = $request->query('staff_member_id');

        return $this->successResponse(SettlementResource::collection($queries->settlements(is_string($staff) ? $staff : null)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/doctor-portal', operationId: 'surgeryClinicDoctorPortal', summary: 'Doctor portal: own surgeries, accrued fees, pending collections and settled statements', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Portal')])]
    public function portal(Request $request, ClinicQueries $queries): JsonResponse
    {
        $requested = $request->query('staff_member_id');
        $member = is_string($requested) && $requested !== ''
            ? ClinicStaffMember::query()->findOrFail($requested)
            : $queries->staffOfUser((string) $request->user()?->getKey());

        if ($member === null) {
            abort(404, $this->message('doctor_not_linked'));
        }

        Gate::authorize('doctorPortal', $member);

        $portal = $queries->doctorPortal($member);

        return $this->successResponse([
            'staff_member' => $portal['staff_member'],
            'upcoming' => ProcedureResource::collection($portal['upcoming']),
            'past' => ProcedureResource::collection($portal['past']),
            'fees' => $portal['fees'],
            'splits' => FeeSplitResource::collection($portal['splits']),
            'settlements' => SettlementResource::collection($portal['settlements']),
        ], $this->message('portal_loaded'));
    }
}
