<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Integration;

use Illuminate\Support\Facades\Schema;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteeStatus;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\LiquidityPlanning\Sources\FlowSource;
use Modules\LiquidityPlanning\Sources\SourceContext;
use Modules\LiquidityPlanning\Support\Flow;

/**
 * Feeds the liquidity forecast (Mod 017) with the future outflows of loans, leases and guarantee commissions: the
 * installments not yet posted (a recalculated plan is picked up at once) and the scheduled commissions.
 */
final class DebtAndLeasingFlowSource implements FlowSource
{
    public function flows(SourceContext $context): array
    {
        if (! Schema::hasTable('loan_leasing_amortization_installments')) {
            return [];
        }

        return [...$this->loanFlows($context), ...$this->leaseFlows($context), ...$this->commissionFlows($context)];
    }

    /**
     * @return list<Flow>
     */
    private function loanFlows(SourceContext $context): array
    {
        $loans = FinancialLoanOrMortgage::query()->outstanding()->where('currency', $context->currency)->get(['id', 'code'])->keyBy('id');
        $flows = [];
        foreach ($this->openRows(ScheduleOwnerType::LOAN, $loans->keys()->all(), $context) as $row) {
            $label = (string) $loans[$row->owner_id]->code.' #'.$row->installment_number;
            $date = $context->onOrAfterStart($row->due_date);
            $principal = $this->amount((string) $row->principal_share);
            $interest = $this->amount(bcadd((string) $row->interest_share, (string) $row->ancillary_fees, 4));
            if ($principal !== null) {
                $flows[] = new Flow($date, Flow::Outflow, Flow::Certain, 'debt_principal', $label, $principal, 'lpApi.category.debt_principal');
            }
            if ($interest !== null) {
                $flows[] = new Flow($date, Flow::Outflow, Flow::Certain, 'debt_interest', $label, $interest, 'lpApi.category.debt_interest');
            }
        }

        return $flows;
    }

    /**
     * @return list<Flow>
     */
    private function leaseFlows(SourceContext $context): array
    {
        $leases = LeasingContractSchedule::query()->outstanding()->where('currency', $context->currency)->get(['id', 'contract_number'])->keyBy('id');
        $flows = [];
        foreach ($this->openRows(ScheduleOwnerType::LEASING, $leases->keys()->all(), $context) as $row) {
            $amount = $this->amount((string) $row->total_installment_amount);
            if ($amount !== null) {
                $flows[] = new Flow($context->onOrAfterStart($row->due_date), Flow::Outflow, Flow::Certain, 'lease', (string) $leases[$row->owner_id]->contract_number.' #'.$row->installment_number, $amount);
            }
        }

        return $flows;
    }

    /**
     * @return list<Flow>
     */
    private function commissionFlows(SourceContext $context): array
    {
        $rows = BankGuaranteeCommission::query()
            ->where('status', BankGuaranteeCommission::SCHEDULED)
            ->whereDate('due_date', '<=', $context->end->toDateString())
            ->whereHas('guarantee', static fn ($query) => $query->where('currency', $context->currency)->whereIn('status', [GuaranteeStatus::ACTIVE->value, GuaranteeStatus::EXPIRING_SOON->value, GuaranteeStatus::PENDING_RELEASE->value]))
            ->with('guarantee:id,guarantee_number')
            ->get();

        $flows = [];
        foreach ($rows as $row) {
            $amount = $this->amount((string) $row->commission_amount);
            if ($amount !== null) {
                $flows[] = new Flow($context->onOrAfterStart($row->due_date), Flow::Outflow, Flow::Certain, 'other', (string) $row->guarantee->guarantee_number.' commission', $amount);
            }
        }

        return $flows;
    }

    /**
     * @param  list<int|string>  $ownerIds
     * @return list<AmortizationInstallment>
     */
    private function openRows(ScheduleOwnerType $type, array $ownerIds, SourceContext $context): array
    {
        if ($ownerIds === []) {
            return [];
        }

        return AmortizationInstallment::query()
            ->where('owner_type', $type->value)
            ->whereIn('owner_id', $ownerIds)
            ->whereIn('payment_status', [InstallmentPaymentStatus::SCHEDULED->value, InstallmentPaymentStatus::OVERDUE->value])
            ->whereDate('due_date', '<=', $context->end->toDateString())
            ->orderBy('due_date')
            ->get()
            ->all();
    }

    private function amount(string $value): ?string
    {
        return bccomp($value, '0', 4) > 0 ? bcadd($value, '0', 2) : null;
    }
}
