<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Contact;
use App\Models\Product;
use Illuminate\Support\Facades\DB;
use Modules\PublicAdministration\Domain\Enums\NsoMatchStatus;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Models\NsoOrder;

/**
 * The manual resolution of what the automatic match could not decide: the customer of the order and the product of each line. When the customer is known the
 * sales order is created (or, if it exists, its lines are linked to the products chosen).
 */
final class NsoOrderResolver
{
    public function __construct(
        private readonly NsoOrderMatcher $matcher,
        private readonly NsoSalesOrderConverter $converter,
        private readonly NsoOrderEvents $events,
    ) {}

    /**
     * @param  array<string, string>  $lineProducts  product id by NSO line id
     *
     * @throws NsoOrderException when a customer, line or product is not known to the company
     */
    public function resolve(NsoOrder $order, ?string $contactId, array $lineProducts, ?string $userId = null): NsoOrder
    {
        if (in_array($order->status, ['cancelled', 'invoiced', 'rejected'], true)) {
            throw new NsoOrderException('order_closed', ['order' => (string) $order->order_id]);
        }

        return DB::transaction(function () use ($order, $contactId, $lineProducts, $userId): NsoOrder {
            if ($contactId !== null) {
                if (! Contact::query()->whereKey($contactId)->exists()) {
                    throw new NsoOrderException('contact_unknown');
                }

                $order->forceFill(['contact_id' => $contactId])->save();
            }

            $lines = $order->lines()->get()->keyBy('line_id');

            foreach ($lineProducts as $lineId => $productId) {
                $line = $lines->get((string) $lineId);

                if ($line === null) {
                    throw new NsoOrderException('line_unknown', ['line' => (string) $lineId]);
                }

                if (! Product::query()->whereKey($productId)->exists()) {
                    throw new NsoOrderException('product_unknown', ['product' => $productId]);
                }

                $line->forceFill(['product_id' => $productId, 'matched_by' => 'manual', 'match_status' => NsoMatchStatus::Matched->value])->save();

                if ($line->sales_order_item_id !== null) {
                    DB::table('sales_order_items')->where('id', $line->sales_order_item_id)->update(['product_id' => $productId]);
                }
            }

            $this->matcher->match($order);
            $this->events->record($order, 'resolved', null, null, $userId, ['contact_id' => $contactId, 'lines' => array_keys($lineProducts), 'match_status' => $order->match_status]);

            if ($order->contact_id !== null && $order->sales_order_id === null) {
                $this->converter->convert($order, $userId);
            }

            return $order->refresh()->load('lines');
        });
    }
}
