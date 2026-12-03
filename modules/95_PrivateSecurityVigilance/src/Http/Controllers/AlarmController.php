<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSecurityVigilance\Application\Services\AlarmService;
use Modules\PrivateSecurityVigilance\Http\Controllers\Concerns\InteractsWithPrivateSecurity;
use Modules\PrivateSecurityVigilance\Http\Requests\ArriveAlarmRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\CloseAlarmRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\DispatchAlarmRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SaveAlarmRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\SignAlarmRequest;
use Modules\PrivateSecurityVigilance\Http\Resources\AlarmResource;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use OpenApi\Attributes as OA;

/**
 * Alarm interventions: reception, dispatch, arrival, closing with the outcome and the evidence, and the customer signature. The SLA is computed at every
 * step.
 */
final class AlarmController extends Controller
{
    use ApiResponse;
    use InteractsWithPrivateSecurity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/private-security/alarm-interventions', operationId: 'privateSecurityAlarmsIndex', summary: 'Alarm interventions (filters: status, site_id, vigilance_contract_id, assigned_guard_id, alarm_type, outcome, sla_met, from, to)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarms')])]
    public function index(AlarmService $alarms): JsonResponse
    {
        Gate::authorize('viewAny', AlarmIntervention::class);

        return $this->paged($alarms->list($this->filters(), $this->perPage()), AlarmResource::class);
    }

    #[OA\Post(path: '/api/v1/private-security/alarm-interventions', operationId: 'privateSecurityAlarmsStore', summary: 'Receive an alarm (progressive report number, SLA target from the contract)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 201, description: 'Alarm')])]
    public function store(SaveAlarmRequest $request, AlarmService $alarms): JsonResponse
    {
        Gate::authorize('create', AlarmIntervention::class);

        return $this->createdResponse(new AlarmResource($alarms->create($request->validated(), $this->userId())), $this->message('alarm_saved'));
    }

    #[OA\Get(path: '/api/v1/private-security/alarm-interventions/{id}', operationId: 'privateSecurityAlarmsShow', summary: 'Digital intervention report with the signature', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarm')])]
    public function show(string $id, AlarmService $alarms): JsonResponse
    {
        $alarm = $alarms->find($id);
        Gate::authorize('view', $alarm);

        return $this->successResponse(new AlarmResource($alarm), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/private-security/alarm-interventions/{id}', operationId: 'privateSecurityAlarmsUpdate', summary: 'Change an unsigned report', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarm')])]
    public function update(SaveAlarmRequest $request, string $id, AlarmService $alarms): JsonResponse
    {
        Gate::authorize('update', $alarms->find($id));

        return $this->successResponse(new AlarmResource($alarms->update($id, $request->validated())), $this->message('alarm_saved'));
    }

    #[OA\Post(path: '/api/v1/private-security/alarm-interventions/{id}/dispatch', operationId: 'privateSecurityAlarmsDispatch', summary: 'Dispatch a guard (blocked with 422 when the guard credentials are missing or expired)', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarm'), new OA\Response(response: 422, description: 'Compliance block')])]
    public function dispatch(DispatchAlarmRequest $request, string $id, AlarmService $alarms): JsonResponse
    {
        Gate::authorize('update', $alarms->find($id));
        $data = $request->validated();

        return $this->successResponse(new AlarmResource($alarms->dispatch($id, $data['assigned_guard_id'], $data['guard_dispatched_at'] ?? null, $data['guard_shift_schedule_id'] ?? null, $this->userId())), $this->message('alarm_dispatched'));
    }

    #[OA\Post(path: '/api/v1/private-security/alarm-interventions/{id}/arrive', operationId: 'privateSecurityAlarmsArrive', summary: 'The guard arrived on site: response times and SLA are measured', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarm')])]
    public function arrive(ArriveAlarmRequest $request, string $id, AlarmService $alarms): JsonResponse
    {
        Gate::authorize('update', $alarms->find($id));

        return $this->successResponse(new AlarmResource($alarms->arrive($id, $request->validated('guard_arrived_at'))), $this->message('alarm_arrived'));
    }

    #[OA\Post(path: '/api/v1/private-security/alarm-interventions/{id}/close', operationId: 'privateSecurityAlarmsClose', summary: 'Close the intervention with outcome, findings, police reference and evidence', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarm')])]
    public function close(CloseAlarmRequest $request, string $id, AlarmService $alarms): JsonResponse
    {
        Gate::authorize('update', $alarms->find($id));

        return $this->successResponse(new AlarmResource($alarms->close($id, $request->validated())), $this->message('alarm_closed'));
    }

    #[OA\Post(path: '/api/v1/private-security/alarm-interventions/{id}/sign', operationId: 'privateSecurityAlarmsSign', summary: 'Customer signature that seals the closed report', security: self::SECURITY, tags: ['Private Security'], responses: [new OA\Response(response: 200, description: 'Alarm')])]
    public function sign(SignAlarmRequest $request, string $id, AlarmService $alarms): JsonResponse
    {
        Gate::authorize('update', $alarms->find($id));
        $data = $request->validated();

        return $this->successResponse(new AlarmResource($alarms->sign($id, $data['customer_signature_data'], $data['customer_signer_name'], $this->userId())), $this->message('alarm_signed'));
    }
}
