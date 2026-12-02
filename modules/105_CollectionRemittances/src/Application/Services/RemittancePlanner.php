<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\CollectionRemittances\Application\Commands\GenerateCollectionRemittanceFileCommand;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\TrafficLight;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Domain\Strategies\BankingCollectionStrategyResolver;
use Modules\CollectionRemittances\Models\BankCreditLine;
use Modules\CollectionRemittances\Models\DirectDebitMandate;
use Modules\Invoicing\Models\InvoiceInstallment;
use Modules\Treasury\Models\BankAccount;

/**
 * Plans a remittance without writing anything: validates every selected installment, builds the lines, and works out the totals, the advance, the
 * estimated interest and the effect on the credit line of the bank. The generation command runs the same plan before it writes, so the simulation
 * the user sees is the check the command applies.
 */
final class RemittancePlanner
{
    /** Accounting modes a batch type may be posted with. */
    private const array ALLOWED_MODES = [
        'CBI_RIBA' => ['AFTER_COLLECTION', 'SUBJECT_TO_COLLECTION'],
        'SEPA_SDD_PAIN_008' => ['AFTER_COLLECTION', 'SUBJECT_TO_COLLECTION'],
        'CH_LSV_PLUS' => ['AFTER_COLLECTION', 'SUBJECT_TO_COLLECTION'],
        'CH_POSTFINANCE_BDD' => ['AFTER_COLLECTION', 'SUBJECT_TO_COLLECTION'],
        'INVOICE_ADVANCE_SBF' => ['SUBJECT_TO_COLLECTION'],
        'FACTORING_PRO_SOLUTO' => ['PRO_SOLUTO'],
        'FACTORING_PRO_SOLVENDO' => ['PRO_SOLVENDO'],
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly InstallmentPortfolio $portfolio,
        private readonly RemittanceLineBuilder $builder,
        private readonly CreditLineService $creditLines,
        private readonly BankingCollectionStrategyResolver $resolver,
    ) {}

    /**
     * @return array{
     *     tenant: Tenant, bank: BankAccount, mode: AccountingMode, currency: string, lines: list<RemittanceLine>, rows: list<array<string, mixed>>,
     *     mandates: list<DirectDebitMandate|null>, refund_ends: list<string|null>, installments: list<InvoiceInstallment>, line: BankCreditLine|null,
     *     total: string, advance_percentage: string, advances: list<string>, advance_total: string, interest: string, commission: string, errors: array<string, list<string>>
     * }
     *
     * @throws CollectionException
     */
    public function plan(GenerateCollectionRemittanceFileCommand $command, int $batchNumber): array
    {
        $tenant = $this->tenantContext->getTenant() ?? throw CollectionException::because('tenant_missing', [], 400);
        $bank = BankAccount::query()->find($command->bankAccountId) ?? throw CollectionException::because('bank_account_not_found', [], 404);
        $type = $command->batchType;
        $mode = $command->accountingMode ?? $type->defaultAccountingMode();

        if (! in_array($mode->value, self::ALLOWED_MODES[$type->value], true)) {
            throw CollectionException::because('invalid_accounting_mode', ['type' => $type->value, 'mode' => $mode->value]);
        }

        // Fails early when the country has no strategy for the type.
        $this->resolver->resolve((string) $tenant->country, $type);

        if ($command->installmentIds === []) {
            throw CollectionException::because('empty_batch');
        }

        $open = $this->portfolio->open(['installment_ids' => $command->installmentIds])->keyBy(static fn (array $row): string => (string) $row['installment']->id);
        $missing = array_values(array_diff($command->installmentIds, $open->keys()->all()));

        if ($missing !== []) {
            throw CollectionException::because('installment_not_eligible', ['installments' => implode(',', $missing)]);
        }

        $currency = (string) $bank->currency;
        $lines = $rows = $mandates = $refundEnds = $installments = $errors = [];
        $used = [];
        $sequence = 0;
        $total = '0.00';

        foreach ($command->installmentIds as $installmentId) {
            $sequence++;
            /** @var array{installment: InvoiceInstallment, invoice: \Modules\Invoicing\Models\SalesInvoice, open_amount: string} $row */
            $row = $open->get($installmentId);

            if ($row['invoice']->currency !== $currency) {
                $errors[$installmentId][] = 'currency_mismatch';
            }

            $built = $this->builder->build($row['installment'], $row['open_amount'], $type, $bank, (string) $tenant->country, $command->executionDate, $batchNumber, $sequence, $used);

            if ($built['errors'] !== []) {
                $errors[$installmentId] = [...($errors[$installmentId] ?? []), ...$built['errors']];
            }

            $lines[] = $built['line'];
            $mandates[] = $built['mandate'];
            $refundEnds[] = $built['refund_window_ends_at'];
            $installments[] = $row['installment'];
            $rows[] = ['installment_id' => $installmentId, 'amount' => $row['open_amount'], 'due_date' => $built['line']->dueDate];
            $total = Calc::add($total, $row['open_amount']);
        }

        $line = null;
        $percentage = '0.00';
        $advances = array_fill(0, count($lines), '0.00');
        $interest = '0.00';
        $commission = '0.00';
        $facility = $this->creditLines->facilityFor($type, $mode);

        if ($facility !== null) {
            $line = $this->creditLines->lineFor($bank->id, $facility, $command->executionDate, $currency, $command->creditLineId);
            $percentage = $command->advancePercentage ?? (string) $line->advance_percentage;
            $commission = (string) $line->commission_fee_amount;

            foreach ($lines as $index => $remitted) {
                $advances[$index] = Calc::advance($remitted->amount, $percentage);
                $interest = Calc::add($interest, Calc::interest($advances[$index], (string) $line->interest_rate_percentage, $command->executionDate, $remitted->dueDate, $currency));
            }
        }

        return [
            'tenant' => $tenant, 'bank' => $bank, 'mode' => $mode, 'currency' => $currency, 'lines' => $lines, 'rows' => $rows, 'mandates' => $mandates,
            'refund_ends' => $refundEnds, 'installments' => $installments, 'line' => $line, 'total' => $total, 'advance_percentage' => $percentage,
            'advances' => $advances, 'advance_total' => array_reduce($advances, static fn (string $carry, string $advance): string => Calc::add($carry, $advance), '0.00'),
            'interest' => $interest, 'commission' => $commission, 'errors' => $errors,
        ];
    }

    /**
     * The numbers shown before the batch is created: totals, advance, interest and the traffic light of the credit line after the batch.
     *
     * @return array<string, mixed>
     */
    public function simulate(GenerateCollectionRemittanceFileCommand $command): array
    {
        $plan = $this->plan($command, 0);
        $line = $plan['line'];
        $after = null;

        if ($line !== null) {
            $used = Calc::add((string) $line->utilized_amount, $plan['advance_total']);
            $percentage = Calc::utilizationPercentage($used, (string) $line->granted_limit_amount);
            $after = [
                'credit_line_id' => $line->id,
                'granted' => (string) $line->granted_limit_amount,
                'utilized_before' => (string) $line->utilized_amount,
                'utilized_after' => $used,
                'available_after' => Calc::sub((string) $line->granted_limit_amount, $used),
                'percentage_after' => $percentage,
                'traffic_light' => TrafficLight::forPercentage($percentage)->value,
                'exceeds' => Calc::compare($used, (string) $line->granted_limit_amount) > 0,
            ];
        }

        return [
            'accounting_mode' => $plan['mode']->value,
            'currency' => $plan['currency'],
            'items' => count($plan['lines']),
            'total_amount' => $plan['total'],
            'advance_percentage' => $plan['advance_percentage'],
            'advance_amount' => $plan['advance_total'],
            'accrued_interest_estimate' => $plan['interest'],
            'commission_amount' => $plan['commission'],
            'credit_line' => $after,
            'errors' => $plan['errors'],
            'valid' => $plan['errors'] === [] && ($after === null || ! $after['exceeds']),
        ];
    }
}
