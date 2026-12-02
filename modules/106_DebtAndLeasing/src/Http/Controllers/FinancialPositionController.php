<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\DebtAndLeasing\Application\Queries\GenerateNotaIntegrativaLeasingReportQuery;
use Modules\DebtAndLeasing\Application\Queries\GetNetFinancialPositionPfnQuery;
use Modules\DebtAndLeasing\Application\Queries\GetRolDeductibilityQuery;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\CommissionBillingFrequency;
use Modules\DebtAndLeasing\Domain\Enums\DayCountConvention;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteePurpose;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteeStatus;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;
use Modules\DebtAndLeasing\Domain\Enums\LoanStatus;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;
use Modules\DebtAndLeasing\Domain\Strategies\ChSaronMortgageLeasingFerStrategy;
use Modules\DebtAndLeasing\Http\Controllers\Concerns\InteractsWithDebt;
use Modules\DebtAndLeasing\Http\Requests\RolDeductibilityRequest;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use OpenApi\Attributes as OA;

/**
 * Dictionary of the module, net financial position (PFN), Nota Integrativa of the leases and Art. 96 TUIR simulation.
 */
final class FinancialPositionController extends Controller
{
    use ApiResponse;
    use InteractsWithDebt;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/debt-leasing/dictionary', operationId: 'debtLeasingDictionary', summary: 'Enumerations and rules of the debt and leasing module', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(): JsonResponse
    {
        Gate::authorize('viewAny', FinancialLoanOrMortgage::class);

        return $this->successResponse([
            'loan_types' => LoanType::values(),
            'mortgage_ranks' => MortgageRank::values(),
            'interest_types' => InterestType::values(),
            'amortization_methods' => AmortizationMethod::values(),
            'amortization_modes' => AmortizationMode::values(),
            'day_count_conventions' => DayCountConvention::values(),
            'installment_frequencies' => InstallmentFrequency::values(),
            'loan_statuses' => LoanStatus::values(),
            'installment_statuses' => InstallmentPaymentStatus::values(),
            'leasing_accounting_methods' => LeasingAccountingMethod::values(),
            'leasing_statuses' => LeasingStatus::values(),
            'guarantee_purposes' => GuaranteePurpose::values(),
            'guarantee_statuses' => GuaranteeStatus::values(),
            'commission_billing_frequencies' => CommissionBillingFrequency::values(),
            'benchmarks' => ReferenceBenchmark::values(),
            'rules' => [
                'second_rank_max_amortization_months' => ChSaronMortgageLeasingFerStrategy::SECOND_RANK_MAX_AMORTIZATION_MONTHS,
                'saron_default_lookback_days' => 5,
                'expiring_soon_days' => (int) config('debt_and_leasing.guarantees.expiring_soon_days'),
                'rol_cap_percent' => '30',
            ],
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/pfn', operationId: 'debtLeasingPfn', summary: 'Net financial position (PFN) by currency, institution, rate type and maturity', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'PFN')])]
    public function pfn(Request $request, GetNetFinancialPositionPfnQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', FinancialLoanOrMortgage::class);
        $assets = [];
        foreach ((array) $request->query('liquid_financial_assets', []) as $currency => $amount) {
            if (is_string($currency) && is_numeric($amount)) {
                $assets[strtoupper($currency)] = (string) $amount;
            }
        }

        return $this->successResponse($query(
            $this->tenantId(),
            $request->query('as_of') === null ? null : (string) $request->query('as_of'),
            $request->query('currency') === null ? null : (string) $request->query('currency'),
            $assets,
        ), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/debt-leasing/nota-integrativa', operationId: 'debtLeasingNotaIntegrativa', summary: 'Art. 2427 n. 22 c.c. table of the leases booked with the patrimonial method', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Reconciliation')])]
    public function notaIntegrativa(Request $request, GenerateNotaIntegrativaLeasingReportQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', FinancialLoanOrMortgage::class);
        $year = $request->query('fiscal_year');

        return $this->successResponse($query($year === null ? null : (int) $year, null, (string) $request->query('tax_rate_percent', '24')), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/debt-leasing/rol-deductibility', operationId: 'debtLeasingRolDeductibility', summary: 'Art. 96 TUIR interest deductibility against 30 % of the ROL, with carry-forwards', security: self::SECURITY, tags: ['Debt and leasing'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function rolDeductibility(RolDeductibilityRequest $request, GetRolDeductibilityQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', FinancialLoanOrMortgage::class);
        $surplus = [];
        foreach ((array) $request->input('opening_surplus', []) as $row) {
            $surplus[(int) $row['fiscal_year']] = (string) $row['amount'];
        }
        $years = array_map(static fn (array $row): array => [
            'fiscal_year' => (int) $row['fiscal_year'],
            'rol' => (string) $row['rol'],
            'interest_income' => isset($row['interest_income']) ? (string) $row['interest_income'] : null,
            'interest_expense' => isset($row['interest_expense']) ? (string) $row['interest_expense'] : null,
        ], (array) $request->input('years'));
        usort($years, static fn (array $a, array $b): int => $a['fiscal_year'] <=> $b['fiscal_year']);

        return $this->successResponse($query($years, (string) ($request->input('opening_excess_interest') ?? '0'), $surplus), $this->message('simulated'));
    }
}
