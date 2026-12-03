<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\DayCountConvention;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;
use Modules\DebtAndLeasing\Http\Requests\Concerns\DebtRules;

/**
 * Create or change a loan or mortgage.
 */
final class SaveLoanRequest extends FormRequest
{
    use DebtRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->requiredWhenCreating();

        return [
            'bank_partner_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'code' => [$required, 'string', 'max:40', Rule::unique('financial_loans_mortgages', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'description' => ['nullable', 'string', 'max:255'],
            'contract_number' => ['nullable', 'string', 'max:80'],
            'ledger_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'interest_expense_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'fees_expense_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'payment_bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'loan_type' => [$required, Rule::enum(LoanType::class)],
            'mortgage_rank' => ['nullable', Rule::enum(MortgageRank::class)],
            'currency' => [$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/'],
            'principal_amount' => [$required, 'numeric', 'gt:0', 'max:999999999999'],
            'disbursement_date' => [$required, 'date_format:Y-m-d'],
            'first_installment_date' => [$required, 'date_format:Y-m-d', 'after:disbursement_date'],
            'duration_months' => [$required, 'integer', 'min:1', 'max:600'],
            'installment_frequency' => [$required, Rule::enum(InstallmentFrequency::class)],
            'interest_type' => [$required, Rule::enum(InterestType::class)],
            'base_rate_percent' => [Rule::requiredIf(fn (): bool => $this->creating() && $this->input('interest_type') === InterestType::FIXED->value), 'nullable', 'numeric', 'min:0', 'max:100'],
            'spread_bps' => ['nullable', 'numeric', 'min:-1000', 'max:10000'],
            'floor_rate_percent' => ['nullable', 'numeric', 'min:-5', 'max:100'],
            'cap_rate_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'saron_lookback_days' => ['nullable', 'integer', 'min:0', 'max:30'],
            'saron_observation_shift' => ['nullable', 'boolean'],
            'amortization_method' => [$required, Rule::enum(AmortizationMethod::class)],
            'amortization_mode' => ['nullable', Rule::enum(AmortizationMode::class)],
            'amortizing_amount' => ['nullable', 'numeric', 'min:0', 'lte:principal_amount'],
            'amortization_months' => ['nullable', 'integer', 'min:1', 'max:600', 'lte:duration_months'],
            'borrower_retirement_date' => ['nullable', 'date_format:Y-m-d'],
            'day_count_convention' => [$required, Rule::enum(DayCountConvention::class)],
            'ancillary_fees_per_installment' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
            'upfront_costs' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
            'early_settlement_penalty_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
