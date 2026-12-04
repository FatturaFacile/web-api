<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DebtAndLeasing\Application\Commands\GenerateLoanAndLeasingAmortizationPlanCommand;
use Modules\DebtAndLeasing\Application\Commands\GenerateLoanAndLeasingAmortizationPlanHandler;
use Modules\DebtAndLeasing\Application\Commands\PostPeriodicInstallmentAndMaxicanoneDeferralCommand;
use Modules\DebtAndLeasing\Application\Commands\PostPeriodicInstallmentAndMaxicanoneDeferralHandler;
use Modules\DebtAndLeasing\Application\Queries\GenerateNotaIntegrativaLeasingReportQuery;
use Modules\DebtAndLeasing\Application\Queries\GetLeasingMaxicanoneScheduleQuery;
use Modules\DebtAndLeasing\Application\Services\InstallmentStatusService;
use Modules\DebtAndLeasing\Application\Services\LeasingService;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Http\Controllers\Concerns\InteractsWithDebt;
use Modules\DebtAndLeasing\Http\Requests\CloseLeaseRequest;
use Modules\DebtAndLeasing\Http\Requests\MarkInstallmentPaidRequest;
use Modules\DebtAndLeasing\Http\Requests\PostInstallmentRequest;
use Modules\DebtAndLeasing\Http\Requests\SaveLeasingRequest;
use Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest;
use Modules\DebtAndLeasing\Http\Resources\InstallmentResource;
use Modules\DebtAndLeasing\Http\Resources\LeasingResource;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Models\MaxicanonePosting;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Lease contracts: register, implicit rate (TIR), schedule, posting, maxicanone deferral and the Nota Integrativa table.
 */
final class LeasingController extends Controller
{
    use ApiResponse;
    use InteractsWithDebt;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/debt-leasing/leasing', operationId: 'debtLeasingLeasingIndex', summary: 'Lease contracts', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Leases')])]
    public function index(Request $request, LeasingService $service): JsonResponse
    {
        Gate::authorize('viewAny', LeasingContractSchedule::class);

        return $this->paged($service->paginate($request->query(), $this->perPage()), LeasingResource::class);
    }

    #[OA\Post(path: '/api/v1/debt-leasing/leasing', operationId: 'debtLeasingLeasingStore', summary: 'Create a lease contract and compute its implicit rate and schedule', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 201, description: 'Lease')])]
    public function store(SaveLeasingRequest $request, LeasingService $service): JsonResponse
    {
        Gate::authorize('create', LeasingContractSchedule::class);

        return $this->successResponse(new LeasingResource($service->create($request->validated(), $this->userId())), $this->message('lease_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/debt-leasing/leasing/{id}', operationId: 'debtLeasingLeasingShow', summary: 'A lease contract', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Lease')])]
    public function show(string $id, LeasingService $service): JsonResponse
    {
        $lease = $service->find($id);
        Gate::authorize('view', $lease);

        return $this->successResponse(new LeasingResource($lease), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/debt-leasing/leasing/{id}', operationId: 'debtLeasingLeasingUpdate', summary: 'Change a lease contract (terms are frozen once an installment is posted)', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Lease')])]
    public function update(string $id, SaveLeasingRequest $request, LeasingService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new LeasingResource($service->update($id, $request->validated(), $this->userId())), $this->message('lease_saved'));
    }

    #[OA\Delete(path: '/api/v1/debt-leasing/leasing/{id}', operationId: 'debtLeasingLeasingDestroy', summary: 'Delete a lease contract without postings', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, LeasingService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('lease_deleted'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/leasing/{id}/close', operationId: 'debtLeasingLeasingClose', summary: 'Redeem, terminate or expire a lease', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Lease')])]
    public function close(string $id, CloseLeaseRequest $request, LeasingService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new LeasingResource($service->close($id, LeasingStatus::from((string) $request->input('status')), $this->userId())), $this->message('lease_saved'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/leasing/{id}/schedule', operationId: 'debtLeasingLeasingSchedule', summary: 'Installment schedule of a lease', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function schedule(string $id, LeasingService $service, InstallmentStatusService $rows): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse(InstallmentResource::collection($rows->schedule(ScheduleOwnerType::LEASING, $id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/leasing/{id}/schedule/generate', operationId: 'debtLeasingLeasingGenerate', summary: 'Regenerate the lease schedule (while no installment is posted)', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Lease')])]
    public function generate(string $id, ScheduleActionRequest $request, LeasingService $service, GenerateLoanAndLeasingAmortizationPlanHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $handler->handle(new GenerateLoanAndLeasingAmortizationPlanCommand(ScheduleOwnerType::LEASING, $id, $this->userId()));

        return $this->successResponse(new LeasingResource($service->find($id)), $this->message('schedule_generated'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/leasing/{id}/installments/post', operationId: 'debtLeasingLeasingPostInstallment', summary: 'Post a lease installment and/or the yearly maxicanone deferral to the Prima Nota', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Posting')])]
    public function post(string $id, PostInstallmentRequest $request, LeasingService $service, PostPeriodicInstallmentAndMaxicanoneDeferralHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $result = $handler->handle(new PostPeriodicInstallmentAndMaxicanoneDeferralCommand(
            ownerType: ScheduleOwnerType::LEASING,
            ownerId: $id,
            postInstallment: $request->boolean('post_installment', true),
            installmentNumber: $request->integer('installment_number') ?: null,
            postingDate: $request->input('posting_date'),
            postMaxicanoneDeferral: $request->boolean('post_maxicanone_deferral'),
            fiscalYear: $request->integer('fiscal_year') ?: null,
            userId: $this->userId(),
        ));

        return $this->successResponse([
            'installment' => $result['installment'] === null ? null : new InstallmentResource($result['installment']),
            'maxicanone' => $result['maxicanone'] instanceof MaxicanonePosting ? [
                'fiscal_year' => $result['maxicanone']->fiscal_year,
                'movement_amount' => bcadd((string) $result['maxicanone']->movement_amount, '0', 2),
                'deferred_end_of_year' => bcadd((string) $result['maxicanone']->deferred_end_of_year, '0', 2),
                'journal_entry_id' => $result['maxicanone']->journal_entry_id,
            ] : null,
        ], $this->message('installment_posted'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/leasing/{id}/installments/{number}/pay', operationId: 'debtLeasingLeasingPayInstallment', summary: 'Confirm the bank settlement of a posted lease installment', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Installment')])]
    public function pay(string $id, int $number, MarkInstallmentPaidRequest $request, LeasingService $service, InstallmentStatusService $rows): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new InstallmentResource($rows->markPaid(ScheduleOwnerType::LEASING, $id, $number, (string) ($request->input('paid_at') ?? now()->toDateString()), $this->userId())), $this->message('installment_paid'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/leasing/{id}/maxicanone', operationId: 'debtLeasingLeasingMaxicanone', summary: 'Multi-year risconto attivo of the maxicanone by fiscal year', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Maxicanone schedule')])]
    public function maxicanone(string $id, LeasingService $service, GetLeasingMaxicanoneScheduleQuery $query): JsonResponse
    {
        $lease = $service->find($id);
        Gate::authorize('view', $lease);

        return $this->successResponse($query($lease), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/leasing/{id}/nota-integrativa', operationId: 'debtLeasingLeasingNotaIntegrativa', summary: 'Art. 2427 n. 22 c.c. reconciliation table of one lease', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Reconciliation')])]
    public function notaIntegrativa(string $id, Request $request, LeasingService $service, GenerateNotaIntegrativaLeasingReportQuery $query): JsonResponse
    {
        Gate::authorize('view', $service->find($id));
        $year = $request->query('fiscal_year');

        return $this->successResponse($query($year === null ? null : (int) $year, $id, (string) $request->query('tax_rate_percent', '24')), $this->message('loaded'));
    }
}
