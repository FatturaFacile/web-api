<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use App\Models\Contact;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\SalesQuoteServiceInterface;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\ProposalStatus;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\MspRenewalProposal;
use Modules\SoftwareMspOperations\Notifications\MspAlertNotification;

/**
 * Renewal of a prepaid-hours pack: when the balance falls under the threshold of the contract a renewal quote ("proposta di rinnovo carnet") is opened on
 * the quote engine of the invoicing module and the responsible roles are notified, once until the balance is topped up again.
 */
final class RenewalService
{
    public function __construct(private readonly SalesQuoteServiceInterface $quotes, private readonly MspNotifier $notifier) {}

    /**
     * The quote a renewal would produce, to show before generating it.
     *
     * @return array<string, mixed>
     */
    public function preview(MspContract $contract, ?string $packHours = null, ?string $unitPrice = null): array
    {
        $hours = Decimal::round($packHours ?? (string) ($contract->getAttributes()['renewal_pack_hours'] ?? '0'), 2);
        $price = Decimal::money($unitPrice ?? (string) ($contract->getAttributes()['renewal_hourly_rate'] ?? '0'));
        $taxRate = Decimal::round((string) ($contract->getAttributes()['renewal_tax_rate'] ?? '22'), 2);
        $net = Decimal::money(Decimal::mul($hours, $price, 8));
        $tax = Decimal::money(Decimal::div(Decimal::mul($net, $taxRate, 8), '100', 8));
        $balance = $contract->balanceHours();

        return [
            'pack_hours' => (float) $hours,
            'unit_price' => (float) $price,
            'tax_rate' => (float) $taxRate,
            'net_amount' => (float) $net,
            'tax_amount' => (float) $tax,
            'gross_amount' => (float) Decimal::add($net, $tax, 2),
            'currency' => (string) $contract->currency,
            'lines' => [['description' => $this->lineText($contract), 'quantity' => (float) $hours, 'unit_price' => (float) $price, 'tax_rate' => (float) $taxRate]],
            'balance_hours' => (float) $balance,
            'rollover_hours_if_renewed' => (float) $this->rolloverOf($contract),
        ];
    }

    /**
     * Opens the renewal quote of the contract and records the proposal.
     *
     * @throws MspException renewal_not_configured|customer_required
     */
    public function propose(MspContract $contract, string $trigger = 'manual', ?string $packHours = null, ?string $unitPrice = null, ?string $userId = null): MspRenewalProposal
    {
        if ($contract->customer_id === null) {
            throw MspException::because('customer_required');
        }

        $preview = $this->preview($contract, $packHours, $unitPrice);

        if ($preview['pack_hours'] <= 0 || $preview['unit_price'] <= 0) {
            throw MspException::because('renewal_not_configured');
        }

        $proposal = DB::transaction(function () use ($contract, $trigger, $preview, $userId): MspRenewalProposal {
            $quote = $this->quotes->createQuote([
                'tenant_id' => (string) $contract->tenant_id,
                'contact_id' => (string) $contract->customer_id,
                'currency' => (string) $contract->currency,
                'notes' => $this->lineText($contract),
                'created_by' => $userId,
            ], [[
                'description' => $this->lineText($contract),
                'quantity' => (string) $preview['pack_hours'],
                'unit_price' => (string) $preview['unit_price'],
                'tax_rate' => (string) $preview['tax_rate'],
                'uom' => 'HUR',
            ]]);

            return MspRenewalProposal::query()->create([
                'msp_contract_id' => (string) $contract->id,
                'quote_id' => (string) $quote->id,
                'status' => ProposalStatus::PROPOSED,
                'trigger' => $trigger,
                'pack_hours' => $preview['pack_hours'],
                'unit_price' => $preview['unit_price'],
                'net_amount' => $preview['net_amount'],
                'currency' => (string) $contract->currency,
                'balance_at_trigger' => $contract->balanceHours(),
                'created_by' => $userId,
            ]);
        });

        $this->notifier->notify(MspAlertNotification::RenewalProposed, ['contract' => $contract->contract_number, 'hours' => $preview['pack_hours']], ['contract_id' => (string) $contract->id, 'quote_id' => $proposal->quote_id]);

        return $proposal;
    }

    /**
     * Called after every deduction: below the threshold the staff is notified (and the renewal quote opened when the contract asks for it), once until the
     * balance rises above the threshold again.
     */
    public function evaluateLowBalance(MspContract $contract): void
    {
        $threshold = (string) ($contract->getAttributes()['min_hours_threshold'] ?? '0');

        if (! in_array($contract->status, [ContractStatus::ACTIVE, ContractStatus::DEPLETED], true)
            || ! Decimal::isPositive($threshold)
            || Decimal::cmp($contract->balanceHours(), $threshold, 4) > 0
            || $contract->low_balance_notified_at !== null) {
            return;
        }

        $contract->forceFill(['low_balance_notified_at' => now()])->save();

        $this->notifier->notify(MspAlertNotification::LowBalance, [
            'contract' => $contract->contract_number,
            'customer' => $this->customerName($contract),
            'balance' => (float) $contract->balanceHours(),
        ], ['contract_id' => (string) $contract->id]);

        $open = MspRenewalProposal::query()->where('msp_contract_id', $contract->id)->where('status', ProposalStatus::PROPOSED->value)->exists();

        if ($contract->auto_renewal_proposal && ! $open) {
            try {
                $this->propose($contract, 'low_balance');
            } catch (MspException) {
                // Renewal terms not configured: the low-balance alert above already told the staff.
            }
        }
    }

    /**
     * @return Collection<int, MspRenewalProposal>
     */
    public function proposals(?string $contractId): Collection
    {
        return MspRenewalProposal::query()
            ->when($contractId !== null && $contractId !== '', static fn ($query) => $query->where('msp_contract_id', $contractId))
            ->with('contract')
            ->orderByDesc('created_at')
            ->get();
    }

    /**
     * Hours that would roll over to a renewed contract under the rollover policy.
     */
    public function rolloverOf(MspContract $contract): string
    {
        $balance = Decimal::max($contract->balanceHours(), '0');
        $policy = $contract->rollover_policy->value;

        return match ($policy) {
            'full' => $balance,
            'capped' => Decimal::min($balance, (string) ($contract->getAttributes()['rollover_cap_hours'] ?? '0')),
            default => '0',
        };
    }

    private function lineText(MspContract $contract): string
    {
        return (string) __('msp_operations.renewal.line', ['contract' => $contract->contract_number]);
    }

    private function customerName(MspContract $contract): string
    {
        $customer = $contract->customer_id !== null ? Contact::query()->find($contract->customer_id) : null;

        return ContactName::of($customer) ?? '';
    }
}
