<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\Contact;
use App\Models\PosTerminal;
use App\Models\Product;
use App\Models\VatCode;
use App\Services\Catalog\PriceResolver;
use Carbon\CarbonInterface;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\OrderTotalsCalculator;
use Modules\PosTerminal\Domain\Services\PosMoney;

/**
 * Prices and totals an order input on the server: product master data, price list tiers (Mod 038), VAT rules and the line arithmetic of
 * the till. A unit price stated by the client (price override at the till, or the price an offline till already charged) is honoured.
 */
final readonly class PosOrderBuilder
{
    public function __construct(private PriceResolver $prices, private OrderTotalsCalculator $totals) {}

    /**
     * @param  array<string, mixed>  $input  validated order input
     * @return array{price_list_id: ?string, lines: list<array<string, mixed>>, subtotal_net: string, total_vat: string, total_gross: string, vat_breakdown: list<array{rate: string, net: string, vat: string, gross: string}>}
     */
    public function build(PosTerminal $terminal, array $input, ?Contact $customer): array
    {
        /** @var list<array<string, mixed>> $rawLines */
        $rawLines = array_values($input['lines'] ?? []);

        if ($rawLines === []) {
            throw PosException::because('order_without_lines');
        }

        $priceListId = $input['price_list_id'] ?? $customer->price_list_id ?? $terminal->default_price_list_id;
        $products = Product::query()->whereIn('id', array_filter(array_column($rawLines, 'product_id')))->get()->keyBy('id');
        $vatCodes = VatCode::query()->whereIn('id', array_filter(array_column($rawLines, 'vat_rate_id')))->get()->keyBy('id');
        $date = now();
        $lines = [];

        foreach ($rawLines as $position => $line) {
            $product = $products->get($line['product_id'] ?? '');

            if (! $product instanceof Product) {
                throw PosException::because('product_not_found', ['product_id' => (string) ($line['product_id'] ?? '')]);
            }

            $quantity = PosMoney::norm($line['quantity'], 4);

            if (! PosMoney::isPositive($quantity, 4)) {
                throw PosException::because('invalid_quantity', ['sku' => (string) $product->sku]);
            }

            $vatCode = isset($line['vat_rate_id']) ? $vatCodes->get($line['vat_rate_id']) : null;
            $unitPrice = isset($line['unit_price_net'])
                ? PosMoney::norm($line['unit_price_net'], 4)
                : $this->resolvePrice($product, $customer, $priceListId, $quantity, $date);

            $lines[] = [
                'product_id' => (string) $product->id,
                'variant_id' => $line['variant_id'] ?? null,
                'lot_or_serial_id' => $line['lot_or_serial_id'] ?? null,
                'description' => (string) (($line['description'] ?? '') !== '' ? $line['description'] : $product->name),
                'barcode_scanned' => $line['barcode_scanned'] ?? null,
                'quantity' => $quantity,
                'unit_price_net' => $unitPrice,
                'discount_percent' => PosMoney::norm($line['discount_percent'] ?? '0'),
                'vat_rate_id' => $vatCode instanceof VatCode ? (string) $vatCode->id : null,
                'vat_rate' => PosMoney::norm($vatCode instanceof VatCode ? ($vatCode->tax_rate_percent ?? $vatCode->rate) : $product->tax_rate),
                'position' => $position,
            ];
        }

        $totals = $this->totals->calculate($lines);

        foreach ($lines as $index => $line) {
            $lines[$index] += $totals['lines'][$index];
        }

        return [
            'price_list_id' => $priceListId === null ? null : (string) $priceListId,
            'lines' => $lines,
            'subtotal_net' => $totals['subtotal_net'],
            'total_vat' => $totals['total_vat'],
            'total_gross' => $totals['total_gross'],
            'vat_breakdown' => $totals['vat_breakdown'],
        ];
    }

    private function resolvePrice(Product $product, ?Contact $customer, mixed $priceListId, string $quantity, CarbonInterface $date): string
    {
        if (is_string($priceListId) && $priceListId !== '') {
            $price = $this->prices->priceInActiveList($priceListId, (string) $product->id, (float) $quantity, $date);

            if ($price !== null) {
                return PosMoney::norm($price, 4);
            }
        }

        return PosMoney::norm($this->prices->resolveDecimal($product, $customer, (float) $quantity, $date)['price'], 4);
    }
}
