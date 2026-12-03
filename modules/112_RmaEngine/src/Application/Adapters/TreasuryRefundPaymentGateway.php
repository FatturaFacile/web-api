<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use Modules\RmaEngine\Application\Contracts\RefundPaymentGateway;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\Treasury\Contracts\PaymentFactoryServiceInterface;
use Modules\Treasury\Models\BankAccount;

/**
 * Bank refund of a credit note: a draft ISO 20022 credit transfer batch (pain.001) from a company bank account in the currency of the refund to
 * the IBAN of the customer. The treasury approval workflow then approves, exports and confirms it (confirmation arrives with the camt statement).
 * Swiss refunds use the Swiss pain.001 format.
 */
final readonly class TreasuryRefundPaymentGateway implements RefundPaymentGateway
{
    public function __construct(private PaymentFactoryServiceInterface $payments) {}

    public function prepare(RmaAuthorization $rma, string $amount, string $beneficiaryName, string $iban, string $reference, ?string $userId): ?GatewayResult
    {
        $account = BankAccount::query()
            ->where('tenant_id', $rma->tenant_id)
            ->where('currency', $rma->currency)
            ->orderByDesc('is_default')
            ->first();

        if ($account === null) {
            return null;
        }

        $swiss = $rma->fiscal_country->value === 'CH';
        $batch = $this->payments->createBatch([
            'tenant_id' => (string) $rma->tenant_id,
            'bank_account_id' => (string) $account->id,
            'batch_reference' => 'RMA-'.$rma->rma_number,
            'format' => $swiss ? 'sepa_pain_001_ch' : 'sepa_pain_001_it',
            'currency' => $rma->currency,
            'execution_date' => now()->addDay()->toDateString(),
        ], [[
            'recipient_type' => 'customer',
            'recipient_id' => (string) $rma->customer_id,
            'recipient_name' => $beneficiaryName,
            'recipient_iban' => $iban,
            'amount' => (float) $amount,
            'currency' => $rma->currency,
            'end_to_end_id' => 'E2E-'.str_replace('-', '', $rma->rma_number),
            'remittance_reference' => $reference,
        ]], $userId);

        return new GatewayResult((string) $batch->id, (string) $batch->batch_reference, $amount, [
            'format' => (string) $batch->format,
            'bank_account_id' => (string) $account->id,
        ]);
    }
}
