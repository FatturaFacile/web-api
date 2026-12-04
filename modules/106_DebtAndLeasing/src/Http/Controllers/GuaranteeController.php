<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DebtAndLeasing\Application\Commands\CheckBankGuaranteeExpiriesAndReleaseAlertsCommand;
use Modules\DebtAndLeasing\Application\Commands\CheckBankGuaranteeExpiriesAndReleaseAlertsHandler;
use Modules\DebtAndLeasing\Application\Services\FacilityService;
use Modules\DebtAndLeasing\Application\Services\GuaranteeService;
use Modules\DebtAndLeasing\Http\Controllers\Concerns\InteractsWithDebt;
use Modules\DebtAndLeasing\Http\Requests\GuaranteeTransitionRequest;
use Modules\DebtAndLeasing\Http\Requests\SaveFacilityRequest;
use Modules\DebtAndLeasing\Http\Requests\SaveGuaranteeRequest;
use Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest;
use Modules\DebtAndLeasing\Http\Resources\AlertResource;
use Modules\DebtAndLeasing\Http\Resources\CommissionResource;
use Modules\DebtAndLeasing\Http\Resources\FacilityResource;
use Modules\DebtAndLeasing\Http\Resources\GuaranteeResource;
use Modules\DebtAndLeasing\Models\BankGuaranteeAlert;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\GuaranteeFacilityLine;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Bank guarantees and sureties: register, facility (castelletto), commissions and the release / renewal alerts.
 */
final class GuaranteeController extends Controller
{
    use ApiResponse;
    use InteractsWithDebt;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/debt-leasing/guarantees', operationId: 'debtLeasingGuaranteesIndex', summary: 'Bank guarantees and sureties', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Guarantees')])]
    public function index(Request $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('viewAny', BankGuaranteeSurety::class);

        return $this->paged($service->paginate($request->query(), $this->perPage()), GuaranteeResource::class);
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantees', operationId: 'debtLeasingGuaranteesStore', summary: 'Register a guarantee and schedule its commissions', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 201, description: 'Guarantee')])]
    public function store(SaveGuaranteeRequest $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('create', BankGuaranteeSurety::class);

        return $this->successResponse(new GuaranteeResource($service->create($request->validated(), $this->userId())), $this->message('guarantee_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/debt-leasing/guarantees/{id}', operationId: 'debtLeasingGuaranteesShow', summary: 'A guarantee', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Guarantee')])]
    public function show(string $id, GuaranteeService $service): JsonResponse
    {
        $guarantee = $service->find($id);
        Gate::authorize('view', $guarantee);

        return $this->successResponse(new GuaranteeResource($guarantee), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/debt-leasing/guarantees/{id}', operationId: 'debtLeasingGuaranteesUpdate', summary: 'Change or renew a guarantee', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Guarantee')])]
    public function update(string $id, SaveGuaranteeRequest $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GuaranteeResource($service->update($id, $request->validated(), $this->userId())), $this->message('guarantee_saved'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/guarantees/{id}/commissions', operationId: 'debtLeasingGuaranteesCommissions', summary: 'Commission schedule of a guarantee', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Commissions')])]
    public function commissions(string $id, GuaranteeService $service): JsonResponse
    {
        $guarantee = $service->find($id);
        Gate::authorize('view', $guarantee);

        return $this->successResponse(CommissionResource::collection($guarantee->commissions()->get()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantees/{id}/release', operationId: 'debtLeasingGuaranteesRelease', summary: 'Mark the original deed as returned (svincolo): the guarantee closes and the commissions stop', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Guarantee')])]
    public function release(string $id, GuaranteeTransitionRequest $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $guarantee = $service->release($id, (string) ($request->input('event_date') ?? now()->toDateString()), $request->input('notes'), $this->userId());

        return $this->successResponse(new GuaranteeResource($guarantee), $this->message('guarantee_released'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantees/{id}/call', operationId: 'debtLeasingGuaranteesCall', summary: 'Register the escussion of a guarantee', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Guarantee')])]
    public function call(string $id, GuaranteeTransitionRequest $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $guarantee = $service->markCalled($id, (string) ($request->input('event_date') ?? now()->toDateString()), $request->input('called_amount') === null ? null : (string) $request->input('called_amount'), $request->input('notes'), $this->userId());

        return $this->successResponse(new GuaranteeResource($guarantee), $this->message('guarantee_called'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantee-commissions/{id}/post', operationId: 'debtLeasingGuaranteeCommissionPost', summary: 'Post a guarantee commission to the Prima Nota', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Commission')])]
    public function postCommission(string $id, GuaranteeTransitionRequest $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('update', BankGuaranteeCommission::query()->findOrFail($id));

        return $this->successResponse(new CommissionResource($service->postCommission($id, $request->input('event_date'), $this->userId())), $this->message('commission_posted'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/guarantee-commissions/forecast', operationId: 'debtLeasingGuaranteeCommissionForecast', summary: 'Commissions expected in a period, by month', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Forecast')])]
    public function forecast(Request $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('viewAny', BankGuaranteeCommission::class);
        $from = (string) $request->query('from', now()->toDateString());
        $to = (string) $request->query('to', now()->addMonths(12)->toDateString());

        return $this->successResponse($service->commissionForecast($from, $to), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/guarantee-alerts', operationId: 'debtLeasingGuaranteeAlerts', summary: 'Alerts about expiring guarantees, renewal notices, release requests and facility utilization', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Alerts')])]
    public function alerts(Request $request): JsonResponse
    {
        Gate::authorize('viewAny', BankGuaranteeAlert::class);
        $alerts = BankGuaranteeAlert::query()
            ->when($request->query('status') !== null, static fn ($query) => $query->where('status', (string) $request->query('status')), static fn ($query) => $query->whereIn('status', [BankGuaranteeAlert::OPEN, BankGuaranteeAlert::ACKNOWLEDGED]))
            ->orderBy('due_date')
            ->limit(200)
            ->get();

        return $this->successResponse(AlertResource::collection($alerts), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantee-alerts/{id}/acknowledge', operationId: 'debtLeasingGuaranteeAlertAcknowledge', summary: 'Acknowledge an alert', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Alert')])]
    public function acknowledge(string $id, ScheduleActionRequest $request, GuaranteeService $service): JsonResponse
    {
        Gate::authorize('update', BankGuaranteeAlert::query()->findOrFail($id));

        return $this->successResponse(new AlertResource($service->acknowledgeAlert($id, $this->userId())), $this->message('alert_acknowledged'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantee-alerts/check', operationId: 'debtLeasingGuaranteeAlertsCheck', summary: 'Run the guarantee expiry and release check now', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function check(ScheduleActionRequest $request, CheckBankGuaranteeExpiriesAndReleaseAlertsHandler $handler): JsonResponse
    {
        Gate::authorize('create', BankGuaranteeAlert::class);

        return $this->successResponse($handler->handle(new CheckBankGuaranteeExpiriesAndReleaseAlertsCommand(now()->toDateString(), $this->userId())), $this->message('guarantees_checked'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/guarantee-facilities', operationId: 'debtLeasingFacilitiesIndex', summary: 'Guarantee facilities (castelletto) with utilization', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Facilities')])]
    public function facilities(FacilityService $service): JsonResponse
    {
        Gate::authorize('viewAny', GuaranteeFacilityLine::class);

        return $this->successResponse(FacilityResource::collection($service->all()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/guarantee-facilities', operationId: 'debtLeasingFacilitiesStore', summary: 'Create a guarantee facility', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 201, description: 'Facility')])]
    public function storeFacility(SaveFacilityRequest $request, FacilityService $service): JsonResponse
    {
        Gate::authorize('create', GuaranteeFacilityLine::class);

        return $this->successResponse(new FacilityResource($service->create($request->validated(), $this->userId())), $this->message('facility_saved'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/debt-leasing/guarantee-facilities/{id}', operationId: 'debtLeasingFacilitiesUpdate', summary: 'Change a guarantee facility', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Facility')])]
    public function updateFacility(string $id, SaveFacilityRequest $request, FacilityService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new FacilityResource($service->update($id, $request->validated(), $this->userId())), $this->message('facility_saved'));
    }
}
