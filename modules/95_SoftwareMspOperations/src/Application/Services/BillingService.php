<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineKind;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineStatus;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspBillingLine;

/**
 * Hands the staged lines (recurring seat fees, pro-rata adjustments, SLA credits) to the invoicing module: one draft invoice per customer and currency, built by
 * the single writer of the sales documents so numbering, VAT and the ledger posting are the ones of every other invoice.
 */
final class BillingService
{
    public function __construct(private readonly InvoicingServiceInterface $invoicing, private readonly TenantContext $tenantContext) {}

    /**
     * Pending lines grouped by customer and currency.
     *
     * @return list<array{customer_id: string|null, customer: Contact|null, currency: string, total_net: string, lines: list<MspBillingLine>}>
     */
    public function pendingGroups(): array
    {
        $groups = [];

        foreach (MspBillingLine::query()->with('customer')->where('status', BillingLineStatus::PENDING->value)->orderBy('created_at')->get() as $line) {
            $key = $line->customer_id.'|'.$line->currency;
            $groups[$key] ??= ['customer_id' => $line->customer_id, 'customer' => $line->customer, 'currency' => (string) $line->currency, 'total_net' => '0', 'lines' => []];
            $groups[$key]['lines'][] = $line;
            $groups[$key]['total_net'] = Decimal::add($groups[$key]['total_net'], (string) $line->getRawOriginal('net_amount'), 2);
        }

        return array_values($groups);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MspBillingLine>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        return MspBillingLine::query()
            ->with('customer')
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['customer_id']), static fn (Builder $query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * Drafts the invoice of the pending lines of a customer (all of them, or the given ones) in the currency of the first line.
     *
     * @param  list<string>|null  $lineIds
     * @return array{invoice_id: string, invoice_number: string, net_total: float, lines: int}
     *
     * @throws MspException no_pending_lines|invoice_total_not_positive
     */
    public function invoiceCustomer(string $customerId, ?array $lineIds, ?string $userId): array
    {
        return DB::transaction(function () use ($customerId, $lineIds, $userId): array {
            $lines = MspBillingLine::query()
                ->where('customer_id', $customerId)
                ->where('status', BillingLineStatus::PENDING->value)
                ->when($lineIds !== null && $lineIds !== [], static fn (Builder $query) => $query->whereIn('id', $lineIds))
                ->orderBy('created_at')
                ->lockForUpdate()
                ->get();

            if ($lines->isEmpty()) {
                throw MspException::because('no_pending_lines');
            }

            $currency = (string) $lines->first()->currency;
            $lines = $lines->filter(static fn (MspBillingLine $line): bool => $line->currency === $currency)->values();
            $net = $lines->reduce(static fn (string $carry, MspBillingLine $line): string => Decimal::add($carry, (string) $line->getRawOriginal('net_amount'), 2), '0');

            if (! Decimal::isPositive($net)) {
                throw MspException::because('invoice_total_not_positive');
            }

            $invoice = $this->invoicing->createInvoice([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'contact_id' => $customerId,
                'invoice_type' => 'standard',
                'date' => now()->toDateString(),
                'due_date' => now()->addDays((int) config('msp_operations.billing.payment_terms_days'))->toDateString(),
                'currency' => $currency,
                'notes' => (string) __('msp_operations.billing.invoice_note'),
                'created_by' => $userId,
            ], $lines->map(fn (MspBillingLine $line): array => $this->item($line))->all());

            foreach ($lines as $line) {
                $line->forceFill(['status' => BillingLineStatus::INVOICED, 'invoice_id' => (string) $invoice->id, 'invoiced_at' => now(), 'updated_by' => $userId])->save();
            }

            return ['invoice_id' => (string) $invoice->id, 'invoice_number' => (string) $invoice->invoice_number, 'net_total' => (float) $net, 'lines' => $lines->count()];
        });
    }

    public function customerName(?MspBillingLine $line): ?string
    {
        return ContactName::of($line?->customer);
    }

    /**
     * Invoice line of a staged line: an adjustment or a credit carries its amount (quantity 1), a fee carries quantity and unit price.
     *
     * @return array<string, mixed>
     */
    private function item(MspBillingLine $line): array
    {
        $amount = in_array($line->kind, [BillingLineKind::PRORATA_ADJUSTMENT, BillingLineKind::SLA_CREDIT], true);

        return [
            'description' => (string) $line->description,
            'quantity' => $amount ? '1' : (string) $line->getRawOriginal('quantity'),
            'unit_price' => $amount ? (string) $line->getRawOriginal('net_amount') : (string) $line->getRawOriginal('unit_price'),
            'tax_rate' => (string) $line->getRawOriginal('tax_rate'),
            'discount_percentage' => '0',
        ];
    }
}
