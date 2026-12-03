<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use App\Models\Invoice;
use App\Models\InvoiceItem;
use App\Models\PosSale;
use App\Models\SalesOrder;
use App\Models\SalesOrderItem;
use App\Models\Tenant;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Carbon;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Support\ReturnSource;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;

/**
 * Loads the original sales a return can refer to (invoices, sales orders and POS receipts of the active company) as normalised ReturnSource objects.
 */
final class ReturnSourceRepository
{
    public function find(string $tenantId, string $type, string $id): ?ReturnSource
    {
        return match ($type) {
            ReturnSource::Invoice => $this->invoice($tenantId, Invoice::query()->where('tenant_id', $tenantId)->whereKey($id)->first()),
            ReturnSource::SalesOrder => $this->order($tenantId, SalesOrder::query()->where('tenant_id', $tenantId)->whereKey($id)->first()),
            ReturnSource::PosSale => $this->pos($tenantId, PosSale::query()->where('tenant_id', $tenantId)->whereKey($id)->first()),
            default => null,
        };
    }

    /**
     * The latest sales of a customer (or matching a document number), newest first.
     *
     * @return list<ReturnSource>
     */
    public function search(string $tenantId, ?string $customerId, ?string $type, ?string $term, int $limit = 20): array
    {
        $sources = [];
        $term = $term === null || trim($term) === '' ? null : trim($term);

        if ($type === null || $type === ReturnSource::Invoice) {
            $query = Invoice::query()->where('tenant_id', $tenantId)->whereNotIn('invoice_type', ['credit_note', 'proforma'])->where('status', '!=', 'cancelled');
            $this->narrow($query, $customerId, $term, 'invoice_number');

            foreach ($query->orderByDesc('date')->limit($limit)->get() as $invoice) {
                $sources[] = $this->invoice($tenantId, $invoice);
            }
        }

        if ($type === null || $type === ReturnSource::SalesOrder) {
            $query = SalesOrder::query()->where('tenant_id', $tenantId)->whereNotIn('status', ['draft', 'cancelled']);
            $this->narrow($query, $customerId, $term, 'order_number');

            foreach ($query->orderByDesc('date')->limit($limit)->get() as $order) {
                $sources[] = $this->order($tenantId, $order);
            }
        }

        if ($type === null || $type === ReturnSource::PosSale) {
            $query = PosSale::query()->where('tenant_id', $tenantId)->where('status', '!=', 'refunded');
            $this->narrow($query, $customerId, $term, 'receipt_number', 'contact_id');

            foreach ($query->orderByDesc('created_at')->limit($limit)->get() as $sale) {
                $sources[] = $this->pos($tenantId, $sale);
            }
        }

        return array_values(array_filter($sources));
    }

    /**
     * @param  Builder<*>  $query
     */
    private function narrow(Builder $query, ?string $customerId, ?string $term, string $numberColumn, string $customerColumn = 'contact_id'): void
    {
        if ($customerId !== null) {
            $query->where($customerColumn, $customerId);
        }

        if ($term !== null) {
            $query->whereRaw('LOWER('.$numberColumn.') LIKE ?', ['%'.mb_strtolower($term).'%']);
        }
    }

    private function invoice(string $tenantId, ?Invoice $invoice): ?ReturnSource
    {
        if ($invoice === null || in_array($invoice->invoice_type, ['credit_note', 'proforma'], true)) {
            return null;
        }

        $lines = [];

        foreach (InvoiceItem::query()->where('invoice_id', $invoice->id)->whereNotNull('product_id')->get() as $item) {
            $lines[(string) $item->id] = $this->line($item, (string) $item->product_id, $item->discount_percentage ?? '0');
        }

        return new ReturnSource(ReturnSource::Invoice, (string) $invoice->id, (string) $invoice->invoice_number, Carbon::parse((string) $invoice->date), $invoice->contact_id === null ? null : (string) $invoice->contact_id, FiscalCountry::fromJurisdiction($invoice->jurisdiction), (string) ($invoice->currency ?? 'EUR'), $lines, (string) $invoice->id, (string) $invoice->status);
    }

    private function order(string $tenantId, ?SalesOrder $order): ?ReturnSource
    {
        if ($order === null) {
            return null;
        }

        $lines = [];

        foreach (SalesOrderItem::query()->where('sales_order_id', $order->id)->whereNotNull('product_id')->get() as $item) {
            $lines[(string) $item->id] = $this->line($item, (string) $item->product_id, $item->discount_percentage ?? '0');
        }

        return new ReturnSource(ReturnSource::SalesOrder, (string) $order->id, (string) $order->order_number, Carbon::parse((string) $order->date), $order->contact_id === null ? null : (string) $order->contact_id, $this->tenantCountry($tenantId), (string) ($order->currency ?? 'EUR'), $lines, null, (string) $order->status);
    }

    private function pos(string $tenantId, ?PosSale $sale): ?ReturnSource
    {
        if ($sale === null) {
            return null;
        }

        $lines = [];

        foreach ($sale->items()->whereNotNull('product_id')->get() as $item) {
            $lines[(string) $item->id] = [
                'id' => (string) $item->id,
                'product_id' => (string) $item->product_id,
                'description' => (string) $item->description,
                'quantity' => Decimal::round($item->quantity, 4),
                'unit_price' => Decimal::round($item->unit_price, 4),
                'tax_rate' => Decimal::round($item->tax_rate, 2),
            ];
        }

        return new ReturnSource(ReturnSource::PosSale, (string) $sale->id, (string) $sale->receipt_number, Carbon::parse((string) $sale->created_at), $sale->contact_id === null ? null : (string) $sale->contact_id, $this->tenantCountry($tenantId), $this->tenantCurrency($tenantId), $lines, null, (string) $sale->status);
    }

    /**
     * @return array{id: string, product_id: string, description: string, quantity: string, unit_price: string, tax_rate: string}
     */
    private function line(InvoiceItem|SalesOrderItem $item, string $productId, mixed $discount): array
    {
        $factor = Decimal::sub('1', Decimal::div((string) $discount, '100'));

        return [
            'id' => (string) $item->id,
            'product_id' => $productId,
            'description' => (string) $item->description,
            'quantity' => Decimal::round($item->quantity, 4),
            'unit_price' => Decimal::round(Decimal::mul($item->unit_price, $factor), 4),
            'tax_rate' => Decimal::round($item->tax_rate, 2),
        ];
    }

    private function tenantCountry(string $tenantId): FiscalCountry
    {
        return FiscalCountry::fromJurisdiction(Tenant::query()->whereKey($tenantId)->value('country'));
    }

    private function tenantCurrency(string $tenantId): string
    {
        return (string) (Tenant::query()->whereKey($tenantId)->value('default_currency') ?? 'EUR');
    }
}
