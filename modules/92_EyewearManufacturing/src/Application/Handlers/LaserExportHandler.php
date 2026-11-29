<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use Modules\EyewearManufacturing\Application\Queries\ExportLaserMarkingJobQuery;
use Modules\EyewearManufacturing\Domain\Enums\LaserFormat;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Models\ProductionLot;
use Modules\EyewearManufacturing\Models\Variant;
use SimpleXMLElement;

/**
 * Laser engraving job of a production lot: one row per variant of the lot with the exact strings of the left and right temple, in the
 * structured formats the marking machines read (CSV, JSON, XML).
 */
final class LaserExportHandler
{
    /**
     * @return array{filename: string, content_type: string, content: string, rows: list<array<string, string|int>>}
     *
     * @throws EyewearException lot_not_found, laser_format_invalid, lot_without_variants
     */
    public function handle(ExportLaserMarkingJobQuery $query): array
    {
        $format = LaserFormat::tryFrom($query->format) ?? throw EyewearException::because('laser_format_invalid', ['format' => $query->format]);
        $lot = ProductionLot::query()->with(['model', 'colorway', 'caliber'])->find($query->lotId) ?? throw EyewearException::because('lot_not_found', [], 404);
        $variants = Variant::query()->where('model_id', $lot->model_id)->where('colorway_id', $lot->colorway_id)->where('caliber_id', $lot->caliber_id)
            ->when($lot->lens_type !== null, static fn ($builder) => $builder->where('lens_type', $lot->lens_type))->orderBy('sku')->get();

        if ($variants->isEmpty()) {
            throw EyewearException::because('lot_without_variants');
        }

        $quantity = $lot->quantity_good > 0 ? $lot->quantity_good : $lot->quantity_planned;
        $rows = $variants->map(static fn (Variant $variant): array => [
            'lot' => (string) $lot->reference,
            'sku' => $variant->sku,
            'ean13' => (string) $variant->ean13,
            'hangtag' => (string) $variant->hangtag_barcode,
            'caliber' => (string) $lot->caliber?->label,
            'colorway' => (string) $lot->colorway?->code,
            'quantity' => $quantity,
            'left_temple' => (string) $variant->laser_left,
            'right_temple' => (string) $variant->laser_right,
        ])->all();
        $name = 'laser-'.$lot->reference;

        return match ($format) {
            LaserFormat::CSV => ['filename' => $name.'.csv', 'content_type' => 'text/csv; charset=utf-8', 'content' => $this->csv($rows), 'rows' => $rows],
            LaserFormat::JSON => ['filename' => $name.'.json', 'content_type' => 'application/json', 'content' => (string) json_encode(['lot' => $lot->reference, 'jobs' => $rows], JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES), 'rows' => $rows],
            LaserFormat::XML => ['filename' => $name.'.xml', 'content_type' => 'application/xml', 'content' => $this->xml((string) $lot->reference, $rows), 'rows' => $rows],
        };
    }

    /**
     * @param  list<array<string, string|int>>  $rows
     */
    private function csv(array $rows): string
    {
        $handle = fopen('php://temp', 'r+');
        fwrite($handle, "\xEF\xBB\xBF");
        fputcsv($handle, array_keys($rows[0]), ';', '"', '');

        foreach ($rows as $row) {
            fputcsv($handle, $row, ';', '"', '');
        }

        rewind($handle);

        return (string) stream_get_contents($handle);
    }

    /**
     * @param  list<array<string, string|int>>  $rows
     */
    private function xml(string $lot, array $rows): string
    {
        $xml = new SimpleXMLElement('<laserJob/>');
        $xml->addAttribute('lot', $lot);

        foreach ($rows as $row) {
            $job = $xml->addChild('item');

            foreach ($row as $key => $value) {
                $job->addChild($key, htmlspecialchars((string) $value, ENT_XML1));
            }
        }

        return (string) $xml->asXML();
    }
}
