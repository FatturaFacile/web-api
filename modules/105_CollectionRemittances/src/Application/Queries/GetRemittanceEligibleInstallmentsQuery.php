<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use App\Services\Tenancy\TenantContext;
use Modules\CollectionRemittances\Application\Services\InstallmentPortfolio;
use Modules\CollectionRemittances\Application\Services\RemittanceLineBuilder;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\Treasury\Models\BankAccount;

/**
 * The open receivables a remittance can take, filtered by payment method, due date range, customer and currency, each with the validation of the
 * chosen batch type: the customer banking coordinates (ABI / CAB) for the Ri.Ba., the active mandate for the direct debits, and the scheme rules.
 */
final readonly class GetRemittanceEligibleInstallmentsQuery
{
    public function __construct(
        private TenantContext $tenantContext,
        private InstallmentPortfolio $portfolio,
        private RemittanceLineBuilder $builder,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  batch_type, bank_account_id, due_from, due_to, payment_method, customer_id, currency
     * @return list<array<string, mixed>>
     */
    public function __invoke(array $filters): array
    {
        $type = BatchType::tryFrom((string) ($filters['batch_type'] ?? ''));
        $bank = ! empty($filters['bank_account_id']) ? BankAccount::query()->find((string) $filters['bank_account_id']) : null;
        $country = (string) ($this->tenantContext->getTenant()?->country ?? 'IT');

        if (! empty($filters['bank_account_id']) && $bank === null) {
            throw CollectionException::because('bank_account_not_found', [], 404);
        }

        if ($bank !== null && empty($filters['currency'])) {
            $filters['currency'] = $bank->currency;
        }

        $rows = [];
        $used = [];
        $sequence = 0;

        foreach ($this->portfolio->open($filters, 200) as $row) {
            $sequence++;
            $validation = ['valid' => true, 'errors' => [], 'mandate_id' => null, 'mandate_reference' => null, 'customer_name' => null];

            if ($type !== null && $bank !== null) {
                $built = $this->builder->build($row['installment'], $row['open_amount'], $type, $bank, $country, (string) ($filters['execution_date'] ?? now()->toDateString()), 0, $sequence, $used);
                $validation = [
                    'valid' => $built['errors'] === [],
                    'errors' => $built['errors'],
                    'mandate_id' => $built['mandate']?->id,
                    'mandate_reference' => $built['mandate']?->unique_mandate_reference,
                    'customer_name' => $built['line']->debtorName,
                ];
            }

            $rows[] = [
                'installment_id' => $row['installment']->id,
                'invoice_id' => $row['invoice']->id,
                'invoice_number' => $row['invoice']->invoice_number,
                'invoice_date' => $row['invoice']->date->toDateString(),
                'customer_id' => $row['invoice']->contact_id,
                'due_date' => $row['installment']->due_date->toDateString(),
                'sequence' => $row['installment']->sequence,
                'amount' => (string) $row['installment']->amount,
                'open_amount' => $row['open_amount'],
                'currency' => $row['invoice']->currency,
                'payment_method' => $row['invoice']->payment_method,
            ] + $validation;
        }

        return $rows;
    }
}
