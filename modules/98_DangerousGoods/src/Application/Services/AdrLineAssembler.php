<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use Modules\DangerousGoods\Domain\Enums\QuantityBasis;
use Modules\DangerousGoods\Domain\Services\QuantityUnits;
use Modules\DangerousGoods\Domain\Services\TunnelCodeResolver;
use Modules\DangerousGoods\Domain\ValueObjects\AdrLine;
use Modules\DangerousGoods\Models\ProductDangerousProfile;
use Modules\Invoicing\Models\SalesDeliveryNoteItem;
use Modules\Invoicing\Models\SalesInvoiceItem;

/**
 * Turns the lines of a document (delivery note, invoice, order draft, tour stop) into the ADR lines of the dangerous goods engine: only the products with a
 * dangerous profile and a catalogue entry become lines; a dangerous product without catalogue entry is reported as unclassified.
 */
final class AdrLineAssembler
{
    public function __construct(private readonly QuantityUnits $units, private readonly TunnelCodeResolver $tunnels) {}

    /**
     * @return array{lines: list<AdrLine>, unclassified: list<string>}
     */
    public function fromDeliveryNote(string $deliveryNoteId): array
    {
        $rows = SalesDeliveryNoteItem::query()->where('delivery_note_id', $deliveryNoteId)->whereNotNull('product_id')->get()
            ->map(static fn (SalesDeliveryNoteItem $item): array => [
                'key' => (string) $item->id, 'product_id' => (string) $item->product_id, 'quantity' => (float) $item->quantity,
                'unit' => $item->uom, 'description' => (string) $item->description,
            ])->all();

        return $this->fromRows($rows);
    }

    /**
     * @return array{lines: list<AdrLine>, unclassified: list<string>}
     */
    public function fromInvoice(string $invoiceId): array
    {
        $rows = SalesInvoiceItem::query()->where('invoice_id', $invoiceId)->whereNotNull('product_id')->get()
            ->map(static fn (SalesInvoiceItem $item): array => [
                'key' => (string) $item->id, 'product_id' => (string) $item->product_id, 'quantity' => (float) $item->quantity,
                'unit' => $item->uom, 'description' => (string) $item->description,
            ])->all();

        return $this->fromRows($rows);
    }

    /**
     * @param  list<array{key?: string, product_id: string, quantity: float|int|string, unit?: string|null, description?: string|null}>  $rows
     * @return array{lines: list<AdrLine>, unclassified: list<string>}
     */
    public function fromRows(array $rows): array
    {
        $productIds = array_values(array_unique(array_map(static fn (array $row): string => (string) $row['product_id'], $rows)));
        $profiles = $productIds === []
            ? collect()
            : ProductDangerousProfile::query()->whereIn('product_id', $productIds)->where('is_dangerous_good', true)->with('catalogEntry')->get()->keyBy('product_id');

        $lines = [];
        $unclassified = [];

        foreach ($rows as $index => $row) {
            $profile = $profiles->get((string) $row['product_id']);

            if (! $profile instanceof ProductDangerousProfile) {
                continue;
            }

            $entry = $profile->catalogEntry;

            if ($entry === null) {
                $unclassified[] = (string) $row['product_id'];

                continue;
            }

            $basis = QuantityBasis::tryFrom((string) $entry->quantity_basis) ?? QuantityBasis::Kilograms;
            [$perUnit, $contentUnit] = $this->content($profile, $basis, $row['unit'] ?? null);

            $lines[] = new AdrLine(
                key: (string) ($row['key'] ?? $row['product_id'].'#'.$index),
                productId: (string) $row['product_id'],
                label: (string) ($row['description'] ?? $entry->proper_shipping_name_en),
                unNumber: $entry->un_number,
                hazardClass: $entry->hazard_class,
                labels: array_values(array_map('strval', (array) $entry->labels)),
                packingGroup: $entry->packing_group,
                classificationCode: $entry->classification_code,
                transportCategory: (int) $entry->transport_category,
                tunnelCode: $this->tunnels->normalize($entry->tunnel_restriction_code),
                basis: $basis,
                quantity: (float) $row['quantity'],
                contentPerUnit: $perUnit,
                contentUnit: $contentUnit,
                densityKgL: $profile->density_kg_l !== null ? (float) $profile->density_kg_l : null,
                isLimitedQuantity: $profile->is_limited_quantity,
                isExceptedQuantity: $profile->is_excepted_quantity,
                environmentallyHazardous: $entry->environmental_hazard,
                netExplosiveMassKg: $profile->net_explosive_mass_kg !== null ? (float) $profile->net_explosive_mass_kg : null,
                properShippingNames: $entry->properShippingNames(),
                technicalNames: array_filter([
                    'it' => $profile->custom_technical_name_it, 'de' => $profile->custom_technical_name_de,
                    'fr' => $profile->custom_technical_name_fr, 'en' => $profile->custom_technical_name_en,
                ], static fn (?string $name): bool => $name !== null && $name !== ''),
            );
        }

        return ['lines' => $lines, 'unclassified' => array_values(array_unique($unclassified))];
    }

    /**
     * Net content of one unit of the line: a kilogram or litre line is its own content, any other unit takes the content declared on the profile (one unit
     * of the basis when nothing is declared).
     *
     * @return array{0: float, 1: QuantityBasis}
     */
    private function content(ProductDangerousProfile $profile, QuantityBasis $basis, ?string $unit): array
    {
        $resolved = $this->units->resolve($unit);

        if ($resolved !== null) {
            return [$resolved['factor'], $resolved['basis']];
        }

        $declared = $profile->content_per_unit !== null ? (float) $profile->content_per_unit : null;

        if ($declared === null || $declared <= 0.0) {
            return [1.0, $basis];
        }

        return [$declared, QuantityBasis::tryFrom((string) $profile->content_unit) ?? $basis];
    }
}
