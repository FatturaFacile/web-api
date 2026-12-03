<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Contact;
use App\Models\Product;
use Modules\PublicAdministration\Domain\Enums\NsoMatchStatus;
use Modules\PublicAdministration\Models\NsoOrder;
use Modules\PublicAdministration\Models\NsoOrderLine;

/**
 * Matches an NSO order to the internal customers and catalogue: the customer by NSO endpoint, IPA office code, Partita IVA or Codice Fiscale (in this order),
 * each line to a product by the code of the supplier, GTIN, AIC, device registry code (Repertorio dei dispositivi medici) or the code of the buyer, looked up
 * as the SKU or the barcode of the product. What cannot be matched stays unmatched, with the reason, for the user to resolve.
 */
final class NsoOrderMatcher
{
    /**
     * Matches the customer and the lines that are not matched yet and stores the outcome on the order.
     */
    public function match(NsoOrder $order): NsoOrder
    {
        $reasons = [];

        if ($order->contact_id === null) {
            $contact = $this->findContact($order);

            if ($contact !== null) {
                $order->contact_id = (string) $contact->getKey();
            }
        }

        if ($order->contact_id === null) {
            $reasons[] = 'customer';
        }

        $matched = 0;
        $lines = $order->lines()->get();

        foreach ($lines as $line) {
            if ($line->product_id === null) {
                [$product, $by] = $this->findProduct($line);

                if ($product !== null) {
                    $line->forceFill(['product_id' => (string) $product->getKey(), 'matched_by' => $by])->save();
                }
            }

            $line->forceFill(['match_status' => $line->product_id !== null ? NsoMatchStatus::Matched->value : NsoMatchStatus::Unmatched->value])->save();

            if ($line->product_id !== null) {
                $matched++;
            } else {
                $reasons[] = 'line:'.$line->line_id;
            }
        }

        $order->match_status = match (true) {
            $reasons === [] => NsoMatchStatus::Matched->value,
            $order->contact_id !== null || $matched > 0 => NsoMatchStatus::Partial->value,
            default => NsoMatchStatus::Unmatched->value,
        };
        $order->unmatched_reasons = $reasons === [] ? null : $reasons;
        $order->save();

        return $order;
    }

    private function findContact(NsoOrder $order): ?Contact
    {
        $attempts = [
            ['nso_endpoint_id', $order->buyer_endpoint_id],
            ['sdi_code', $order->buyer_ipa_code],
        ];

        foreach ($attempts as [$column, $value]) {
            if ($value !== null && $value !== '') {
                $contact = Contact::query()->where($column, $value)->first();

                if ($contact !== null) {
                    return $contact;
                }
            }
        }

        if ($order->buyer_vat !== null && $order->buyer_vat !== '') {
            $vat = strtoupper((string) preg_replace('/^IT/i', '', $order->buyer_vat));
            $contact = Contact::query()->whereIn('vat_number', [$vat, 'IT'.$vat])->first();

            if ($contact !== null) {
                return $contact;
            }
        }

        if ($order->buyer_fiscal_code !== null && $order->buyer_fiscal_code !== '') {
            return Contact::query()->where('fiscal_code', strtoupper($order->buyer_fiscal_code))->first();
        }

        return null;
    }

    /**
     * @return array{0: ?Product, 1: ?string} the product and the code that matched it
     */
    private function findProduct(NsoOrderLine $line): array
    {
        $codes = [
            'supplier_code' => $line->supplier_item_code,
            'gtin' => $line->gtin,
            'aic' => $line->aic_code,
            'dm' => $line->dm_code,
            'buyer_code' => $line->buyer_item_code,
        ];

        foreach ($codes as $by => $code) {
            if ($code === null || trim($code) === '') {
                continue;
            }

            $code = trim($code);
            $product = Product::query()->where(static fn ($query) => $query->where('sku', $code)->orWhere('barcode', $code))->first();

            if ($product !== null) {
                return [$product, $by];
            }
        }

        return [null, null];
    }
}
