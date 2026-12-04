<?php

declare(strict_types=1);

namespace Modules\Hse\Presentation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Closure;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Hse\Application\Services\SafetyAppointmentService;
use Modules\Hse\Domain\Exceptions\HseException;
use Modules\Hse\Domain\Exceptions\HseNotFoundException;
use Modules\Hse\Infrastructure\Models\SafetyAppointment;
use Modules\Hse\Presentation\Http\Requests\SaveSafetyAppointmentRequest;
use Modules\Hse\Presentation\Http\Resources\SafetyAppointmentResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

final class SafetyAppointmentController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly TenantContext $tenantContext, private readonly SafetyAppointmentService $service) {}

    #[OA\Get(path: '/api/v1/hse/appointments', operationId: 'listHseSafetyAppointments', summary: 'Safety appointments (RSPP, RLS, fire, first aid, preposto, CH roles)', description: 'Filters: employee_id, role, active (valid today), lacking_certificate (the appointee holds no valid required certificate).', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HSE'], responses: [new OA\Response(response: 200, description: 'The appointments')])]
    public function index(Request $request): JsonResponse
    {
        $today = CarbonImmutable::today();
        $appointments = SafetyAppointment::query()->where('tenant_id', $this->tenantId())
            ->when($request->filled('employee_id'), fn ($q) => $q->where('employee_id', (string) $request->query('employee_id')))
            ->when($request->filled('role'), fn ($q) => $q->where('role', (string) $request->query('role')))
            ->orderBy('valid_from')->get()
            ->when($request->boolean('active'), fn ($c) => $c->filter(fn (SafetyAppointment $a): bool => $a->isActiveAt($today)))
            ->when($request->boolean('lacking_certificate'), fn ($c) => $c->filter(fn (SafetyAppointment $a): bool => $a->isActiveAt($today) && $this->service->compliance($a, $today)['lacks_valid_certificate']))
            ->values();

        return $this->successResponse(SafetyAppointmentResource::collection($appointments));
    }

    #[OA\Post(path: '/api/v1/hse/appointments', operationId: 'createHseSafetyAppointment', summary: 'Appoint an employee to a safety role', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HSE'], responses: [new OA\Response(response: 201, description: 'The appointment'), new OA\Response(response: 422, description: 'Rule violation')])]
    public function store(SaveSafetyAppointmentRequest $request): JsonResponse
    {
        /** @var array{employee_id: string, role: string, valid_from: string, valid_to?: string|null, appointing_document_reference?: string|null, document_id?: string|null, notes?: string|null} $data */
        $data = $request->validated();

        return $this->guarded(fn (): JsonResponse => $this->successResponse(
            new SafetyAppointmentResource($this->service->create($this->tenantId(), $data, $this->userId())), statusCode: Response::HTTP_CREATED,
        ));
    }

    #[OA\Put(path: '/api/v1/hse/appointments/{id}', operationId: 'updateHseSafetyAppointment', summary: 'Change the validity or the document of an appointment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HSE'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The appointment')])]
    public function update(SaveSafetyAppointmentRequest $request, string $id): JsonResponse
    {
        /** @var array{valid_from?: string, valid_to?: string|null, appointing_document_reference?: string|null, document_id?: string|null, notes?: string|null} $data */
        $data = $request->validated();

        return $this->guarded(fn (): JsonResponse => $this->successResponse(
            new SafetyAppointmentResource($this->service->update($this->tenantId(), $id, $data, $this->userId())),
        ));
    }

    #[OA\Post(path: '/api/v1/hse/appointments/{id}/revoke', operationId: 'revokeHseSafetyAppointment', summary: 'Revoke an appointment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['HSE'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The revoked appointment')])]
    public function revoke(string $id): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse(
            new SafetyAppointmentResource($this->service->revoke($this->tenantId(), $id, $this->userId())),
        ));
    }

    private function tenantId(): string
    {
        return (string) $this->tenantContext->getTenantId();
    }

    private function userId(): ?string
    {
        $id = auth()->id();

        return $id === null ? null : (string) $id;
    }

    /**
     * @param  Closure(): JsonResponse  $action
     */
    private function guarded(Closure $action): JsonResponse
    {
        try {
            return $action();
        } catch (HseNotFoundException $exception) {
            return $this->problemDetailsResponse('Not Found', $exception->getMessage(), Response::HTTP_NOT_FOUND);
        } catch (HseException $exception) {
            return $this->problemDetailsResponse('HSE Rule Violation', $exception->getMessage(), Response::HTTP_UNPROCESSABLE_ENTITY);
        }
    }
}
