<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Actions\Sales\ConvertToInvoice;
use App\Models\Invoice;
use App\Models\SalesOrder;
use Illuminate\Support\Facades\DB;
use Modules\PublicAdministration\Domain\Enums\NsoOrderStatus;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Models\NsoOrder;

/**
 * Generates the public administration invoice of an accepted NSO order from its sales order, through the invoicing of orders of the sales API, and stamps on
 * it what the FatturaPA file needs: the link to the NSO order (the triplet of the DatiOrdineAcquisto block), the CIG / CUP of the order and of its lines, and
 * the split payment of the public administration.
 */
final class NsoInvoiceGenerator
{
    public function __construct(
        private readonly ConvertToInvoice $conversion,
        private readonly NsoOrderEvents $events,
    ) {}

    /**
     * @throws NsoOrderException when the order is not accepted, has no sales order or is already invoiced
     */
    public function generate(NsoOrder $order, ?string $userId = null): Invoice
    {
        if ($order->status === NsoOrderStatus::Invoiced->value || $order->invoice_id !== null) {
            throw new NsoOrderException('already_invoiced', ['order' => (string) $order->order_id]);
        }

        if ($order->status !== NsoOrderStatus::Accepted->value) {
            throw new NsoOrderException('not_accepted', ['order' => (string) $order->order_id]);
        }

        if ($order->sales_order_id === null) {
            throw new NsoOrderException('no_sales_order');
        }

        return DB::transaction(function () use ($order, $userId): Invoice {
            $salesOrder = SalesOrder::query()->findOrFail($order->sales_order_id);
            $invoice = $this->conversion->fromOrder($salesOrder);

            $order->forceFill(['invoice_id' => (string) $invoice->id, 'status' => NsoOrderStatus::Invoiced->value])->save();
            $this->events->record($order, 'invoiced', NsoOrderStatus::Accepted->value, NsoOrderStatus::Invoiced->value, $userId, ['invoice_id' => (string) $invoice->id]);

            return $invoice;
        });
    }
}
