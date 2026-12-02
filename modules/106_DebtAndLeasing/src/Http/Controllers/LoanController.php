<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DebtAndLeasing\Application\Commands\ConfirmLoanChangeCommand;
use Modules\DebtAndLeasing\Application\Commands\ConfirmLoanChangeHandler;
use Modules\DebtAndLeasing\Application\Commands\GenerateLoanAndLeasingAmortizationPlanCommand;
use Modules\DebtAndLeasing\Application\Commands\GenerateLoanAndLeasingAmortizationPlanHandler;
use Modules\DebtAndLeasing\Application\Commands\PostPeriodicInstallmentAndMaxicanoneDeferralCommand;
use Modules\DebtAndLeasing\Application\Commands\PostPeriodicInstallmentAndMaxicanoneDeferralHandler;
use Modules\DebtAndLeasing\Application\Queries\GetLoanComplianceQuery;
use Modules\DebtAndLeasing\Application\Queries\SimulateEarlySettlementOrRenegotiationQuery;
use Modules\DebtAndLeasing\Application\Services\InstallmentStatusService;
use Modules\DebtAndLeasing\Application\Services\LoanService;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Http\Controllers\Concerns\InteractsWithDebt;
use Modules\DebtAndLeasing\Http\Requests\MarkInstallmentPaidRequest;
use Modules\DebtAndLeasing\Http\Requests\PostInstallmentRequest;
use Modules\DebtAndLeasing\Http\Requests\SaveLoanRequest;
use Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest;
use Modules\DebtAndLeasing\Http\Requests\SimulationRequest;
use Modules\DebtAndLeasing\Http\Resources\InstallmentResource;
use Modules\DebtAndLeasing\Http\Resources\LoanResource;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Loans and mortgages: register, amortization plan, posting, what-if simulation, early settlement and renegotiation.
 */
final class LoanController extends Controller
{
    use ApiResponse;
    use InteractsWithDebt;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/debt-leasing/loans', operationId: 'debtLeasingLoansIndex', summary: 'Loans and mortgages', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loans')])]
    public function index(Request $request, LoanService $service): JsonResponse
    {
        Gate::authorize('viewAny', FinancialLoanOrMortgage::class);

        return $this->paged($service->paginate($request->query(), $this->perPage()), LoanResource::class);
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans', operationId: 'debtLeasingLoansStore', summary: 'Create a loan or mortgage and generate its amortization plan', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 201, description: 'Loan')])]
    public function store(SaveLoanRequest $request, LoanService $service): JsonResponse
    {
        Gate::authorize('create', FinancialLoanOrMortgage::class);

        return $this->successResponse(new LoanResource($service->create($request->validated(), $this->userId())), $this->message('loan_saved'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/debt-leasing/loans/{id}', operationId: 'debtLeasingLoansShow', summary: 'A loan or mortgage', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loan')])]
    public function show(string $id, LoanService $service): JsonResponse
    {
        $loan = $service->find($id);
        Gate::authorize('view', $loan);

        return $this->successResponse(new LoanResource($loan), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/debt-leasing/loans/{id}', operationId: 'debtLeasingLoansUpdate', summary: 'Change a loan or mortgage (terms are frozen once an installment is posted)', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loan')])]
    public function update(string $id, SaveLoanRequest $request, LoanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new LoanResource($service->update($id, $request->validated(), $this->userId())), $this->message('loan_saved'));
    }

    #[OA\Delete(path: '/api/v1/debt-leasing/loans/{id}', operationId: 'debtLeasingLoansDestroy', summary: 'Delete a draft loan', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, LoanService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('loan_deleted'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/activate', operationId: 'debtLeasingLoansActivate', summary: 'Activate a draft loan', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loan')])]
    public function activate(string $id, ScheduleActionRequest $request, LoanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new LoanResource($service->activate($id, $this->userId())), $this->message('loan_activated'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/loans/{id}/schedule', operationId: 'debtLeasingLoansSchedule', summary: 'Amortization schedule of a loan', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function schedule(string $id, LoanService $service, InstallmentStatusService $rows): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse(InstallmentResource::collection($rows->schedule(ScheduleOwnerType::LOAN, $id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/schedule/generate', operationId: 'debtLeasingLoansGenerate', summary: 'Generate or recalculate the amortization plan (future installments only)', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loan')])]
    public function generate(string $id, ScheduleActionRequest $request, LoanService $service, GenerateLoanAndLeasingAmortizationPlanHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $handler->handle(new GenerateLoanAndLeasingAmortizationPlanCommand(ScheduleOwnerType::LOAN, $id, $this->userId()));

        return $this->successResponse(new LoanResource($service->find($id)), $this->message('schedule_generated'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/installments/post', operationId: 'debtLeasingLoansPostInstallment', summary: 'Post the next (or a given) installment to the Prima Nota', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Installment')])]
    public function post(string $id, PostInstallmentRequest $request, LoanService $service, PostPeriodicInstallmentAndMaxicanoneDeferralHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $result = $handler->handle(new PostPeriodicInstallmentAndMaxicanoneDeferralCommand(
            ownerType: ScheduleOwnerType::LOAN,
            ownerId: $id,
            installmentNumber: $request->integer('installment_number') ?: null,
            postingDate: $request->input('posting_date'),
            userId: $this->userId(),
        ));

        return $this->successResponse(new InstallmentResource($result['installment']), $this->message('installment_posted'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/installments/{number}/pay', operationId: 'debtLeasingLoansPayInstallment', summary: 'Confirm the bank settlement of a posted installment', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Installment')])]
    public function pay(string $id, int $number, MarkInstallmentPaidRequest $request, LoanService $service, InstallmentStatusService $rows): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new InstallmentResource($rows->markPaid(ScheduleOwnerType::LOAN, $id, $number, (string) ($request->input('paid_at') ?? now()->toDateString()), $this->userId())), $this->message('installment_paid'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/simulate', operationId: 'debtLeasingLoansSimulate', summary: 'What-if early settlement, rate shift or renegotiation (nothing is written)', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(string $id, SimulationRequest $request, LoanService $service, SimulateEarlySettlementOrRenegotiationQuery $query): JsonResponse
    {
        $loan = $service->find($id);
        Gate::authorize('view', $loan);

        return $this->successResponse($query($loan, $request->validated()), $this->message('simulated'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/early-settlement', operationId: 'debtLeasingLoansSettle', summary: 'Confirm an early settlement', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loan')])]
    public function settle(string $id, SimulationRequest $request, LoanService $service, ConfirmLoanChangeHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $result = $handler->settle(new ConfirmLoanChangeCommand($id, (string) $request->input('target_date'), $request->input('penalty_percent'), userId: $this->userId()));

        return $this->successResponse(['loan' => new LoanResource($service->find($id)), 'payoff' => $result['payoff']], $this->message('loan_settled'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/loans/{id}/renegotiate', operationId: 'debtLeasingLoansRenegotiate', summary: 'Confirm a rate renegotiation', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Loan')])]
    public function renegotiate(string $id, SimulationRequest $request, LoanService $service, ConfirmLoanChangeHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $newRate = $request->input('new_rate_percent');
        if ($newRate === null && $request->input('rate_shift_bps') !== null) {
            $simulation = app(SimulateEarlySettlementOrRenegotiationQuery::class)($service->find($id), $request->validated());
            $newRate = $simulation['renegotiation']['new_rate_percent'] ?? null;
        }
        $result = $handler->renegotiate(new ConfirmLoanChangeCommand(
            loanId: $id,
            effectiveDate: (string) $request->input('target_date'),
            newRatePercent: $newRate === null ? null : (string) $newRate,
            newRemainingInstallments: $request->integer('new_remaining_installments') ?: null,
            renegotiationCost: (string) ($request->input('renegotiation_cost') ?? '0'),
            userId: $this->userId(),
        ));

        return $this->successResponse(['loan' => new LoanResource($result['loan']), 'payoff' => $result['payoff']], $this->message('loan_renegotiated'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/loans/{id}/compliance', operationId: 'debtLeasingLoansCompliance', summary: 'Legal rules and usury / rank findings of a loan', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Compliance')])]
    public function compliance(string $id, LoanService $service, GetLoanComplianceQuery $query): JsonResponse
    {
        $loan = $service->find($id);
        Gate::authorize('view', $loan);

        return $this->successResponse($query($loan), $this->message('loaded'));
    }
}
