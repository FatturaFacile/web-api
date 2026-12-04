<?php

declare(strict_types=1);

namespace Modules\Fleet\Services\Import;

use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Fleet\Models\FleetImportBatch;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Services\ExpenseService;
use Modules\Fleet\Services\VehicleService;

/**
 * Imports a fuel card or Telepass file into the expense log. Each row is matched to a vehicle by plate, split by the fiscal
 * strategy of the vehicle, raises its odometer and books its energy in the carbon footprint (all by the expense service). A row
 * is imported once: its reference (the one of the provider, or a hash of the plate, time, quantity, amount and station) is stored on
 * the expense and a second import of the same line is counted as a duplicate. A preview (dry run) reads and checks the file without
 * writing anything.
 */
final readonly class FuelCardImportService
{
    private const int PreviewRows = 200;

    private const int MaxErrors = 100;

    public function __construct(private FleetCsvParser $parser, private ExpenseService $expenses) {}

    /**
     * @param  array<string, string|int>  $mapping
     * @return array<string, mixed>
     */
    public function import(string $tenantId, string $content, ?string $filename, string $provider, array $mapping, bool $dryRun, ?string $defaultVatRate, ?string $actorId): array
    {
        $parsed = $this->parser->parse($content, $provider, $mapping);
        $vehicles = $this->vehiclesByPlate($tenantId);
        $isToll = in_array($parsed->provider, FleetCsvParser::TollProviders, true);

        $imported = 0;
        $duplicates = 0;
        $errors = [];
        $preview = [];
        $batchId = null;
        $batch = null;

        if (! $dryRun) {
            $batch = FleetImportBatch::create([
                'tenant_id' => $tenantId,
                'provider' => $parsed->provider,
                'source_filename' => $filename,
                'file_hash' => hash('sha256', $content),
                'total_rows' => count($parsed->rows),
                'column_mapping' => $parsed->columns,
                'status' => 'completed',
                'imported_by' => $actorId,
            ]);
            $batchId = $batch->id;
        }

        $seen = [];

        foreach ($parsed->rows as $row) {
            $outcome = $this->row($tenantId, $row, $parsed->provider, $isToll, $vehicles, $defaultVatRate, $dryRun, $batchId, $actorId, $seen);

            if (in_array($outcome['status'], ['imported', 'ok'], true)) {
                $imported++;
            } elseif ($outcome['status'] === 'duplicate') {
                $duplicates++;
            } elseif (count($errors) < self::MaxErrors) {
                $errors[] = ['line' => $row['line'], 'message' => $outcome['message']];
            }

            if (count($preview) < self::PreviewRows) {
                $preview[] = ['line' => $row['line'], 'status' => $outcome['status'], 'message' => $outcome['message'], ...$outcome['row']];
            }
        }

        $errorCount = count($parsed->rows) - $imported - $duplicates;

        if ($batch !== null) {
            $batch->update([
                'imported_rows' => $imported,
                'duplicate_rows' => $duplicates,
                'error_rows' => $errorCount,
                'errors' => $errors,
                'status' => $errorCount === 0 ? 'completed' : ($imported > 0 ? 'partial' : ($duplicates > 0 ? 'completed' : 'failed')),
            ]);
        }

        return [
            'batch_id' => $batchId,
            'dry_run' => $dryRun,
            'provider' => $parsed->provider,
            'delimiter' => $parsed->delimiter,
            'headers' => $parsed->headers,
            'column_mapping' => $parsed->columns,
            'total_rows' => count($parsed->rows),
            'imported_rows' => $imported,
            'duplicate_rows' => $duplicates,
            'error_rows' => $errorCount,
            'errors' => $errors,
            'preview' => $preview,
        ];
    }

    /**
     * @param  array{line: int, values: array<string, string>}  $row
     * @param  array<string, FleetVehicle>  $vehicles
     * @param  array<string, true>  $seen
     * @return array{status: string, message: string|null, row: array<string, mixed>}
     */
    private function row(string $tenantId, array $row, string $provider, bool $isToll, array $vehicles, ?string $defaultVatRate, bool $dryRun, ?string $batchId, ?string $actorId, array &$seen): array
    {
        $values = $row['values'];
        $summary = ['plate' => $values['plate'] ?? null, 'date' => $values['date'] ?? null, 'product' => $values['product'] ?? null, 'quantity' => $values['quantity'] ?? null, 'gross_amount' => $values['gross'] ?? null];
        $fail = static fn (string $message): array => ['status' => 'error', 'message' => $message, 'row' => $summary];

        $date = FleetCsvParser::date($values['date'] ?? '');

        if ($date === null) {
            return $fail((string) __('fleet_fiscal_errors.csv.row_date', ['value' => $values['date'] ?? '']));
        }

        $vehicle = $vehicles[self::plateKey($values['plate'] ?? '')] ?? null;

        if ($vehicle === null) {
            return $fail((string) __('fleet_fiscal_errors.csv.row_plate', ['plate' => $values['plate'] ?? '']));
        }

        $category = $isToll ? ExpenseCategory::HighwayToll : ExpenseCategory::FuelOrEvCharging;
        $fuelType = null;

        if (! $isToll) {
            $fuelType = FleetCsvParser::fuelType($values['product'] ?? '');

            if ($fuelType === null) {
                return $fail((string) __('fleet_fiscal_errors.csv.row_product', ['product' => $values['product'] ?? '']));
            }
        }

        $amounts = $this->amounts($values, $vehicle, $defaultVatRate);

        if ($amounts === null) {
            return $fail((string) __('fleet_fiscal_errors.csv.row_amount'));
        }

        $quantity = FleetCsvParser::decimal($values['quantity'] ?? '');
        $odometer = FleetCsvParser::decimal($values['odometer'] ?? '');
        $reference = $this->reference($provider, $values, $vehicle, $date->format('Y-m-d H:i:s'));

        if (isset($seen[$reference]) || FleetExpenseLog::query()->where('tenant_id', $tenantId)->where('external_reference', $reference)->exists()) {
            return ['status' => 'duplicate', 'message' => null, 'row' => $summary];
        }

        $seen[$reference] = true;
        $data = [
            'vehicle_id' => $vehicle->id,
            'transaction_date' => $date->toDateString(),
            'expense_category' => $category->value,
            'fuel_type' => $fuelType,
            'fuel_liters_or_kwh' => $quantity !== null && FleetDecimal::isPositive($quantity) && ! $isToll ? $quantity : null,
            'odometer_km' => $odometer !== null && FleetDecimal::isPositive($odometer) ? (int) round((float) $odometer) : null,
            ...$amounts,
            'currency' => ($values['currency'] ?? '') !== '' ? strtoupper(substr($values['currency'], 0, 3)) : null,
            'vendor' => $provider === 'generic' ? null : strtoupper($provider),
            'external_reference' => $reference,
            'notes' => ($values['station'] ?? '') !== '' ? $values['station'] : null,
        ];

        if ($data['currency'] === null) {
            unset($data['currency']);
        }

        if ($dryRun) {
            return ['status' => 'ok', 'message' => null, 'row' => $summary];
        }

        try {
            try {
                $this->expenses->create($tenantId, $data, FleetExpenseLog::SourceCsv, $batchId, $actorId);
            } catch (ValidationException $exception) {
                if (! array_key_exists('odometer_km', $exception->errors()) || $data['odometer_km'] === null) {
                    throw $exception;
                }

                // An odometer that contradicts the readings of the vehicle is left out; the expense is still recorded.
                $this->expenses->create($tenantId, [...$data, 'odometer_km' => null], FleetExpenseLog::SourceCsv, $batchId, $actorId);
            }
        } catch (ValidationException $exception) {
            return $fail(collect($exception->errors())->flatten()->first() ?? $exception->getMessage());
        }

        return ['status' => 'imported', 'message' => null, 'row' => $summary];
    }

    /**
     * @param  array<string, string>  $values
     * @return array{net_amount: string, vat_amount: string, gross_amount: string}|null
     */
    private function amounts(array $values, FleetVehicle $vehicle, ?string $defaultVatRate): ?array
    {
        $net = FleetCsvParser::decimal($values['net'] ?? '');
        $vat = FleetCsvParser::decimal($values['vat'] ?? '');
        $gross = FleetCsvParser::decimal($values['gross'] ?? '');

        if ($net === null && $gross === null) {
            return null;
        }

        $rate = $defaultVatRate ?? (FiscalJurisdiction::tryFrom((string) $vehicle->fiscal_jurisdiction) === FiscalJurisdiction::Switzerland ? '8.1' : '22');

        if ($vat === null) {
            if ($gross !== null) {
                $net = FleetDecimal::round(FleetDecimal::div($gross, FleetDecimal::add('1', FleetDecimal::div($rate, '100'))));
                $vat = FleetDecimal::sub($gross, $net);
            } else {
                $vat = FleetDecimal::percentOf((string) $net, $rate);
            }
        }

        $net ??= FleetDecimal::sub((string) $gross, $vat);
        $gross ??= FleetDecimal::add($net, $vat);

        return ['net_amount' => FleetDecimal::round($net), 'vat_amount' => FleetDecimal::round($vat), 'gross_amount' => FleetDecimal::round($gross)];
    }

    /**
     * @param  array<string, string>  $values
     */
    private function reference(string $provider, array $values, FleetVehicle $vehicle, string $timestamp): string
    {
        $own = trim($values['reference'] ?? '');
        $key = $own !== '' ? $own : substr(sha1(implode('|', [$vehicle->id, $timestamp, $values['quantity'] ?? '', $values['gross'] ?? $values['net'] ?? '', $values['station'] ?? ''])), 0, 24);

        return Str::limit('csv:'.$provider.':'.$key, 190, '');
    }

    /**
     * @return array<string, FleetVehicle>
     */
    private function vehiclesByPlate(string $tenantId): array
    {
        $map = [];

        foreach (FleetVehicle::query()->where('tenant_id', $tenantId)->get() as $vehicle) {
            $map[self::plateKey($vehicle->license_plate)] = $vehicle;
        }

        return $map;
    }

    private static function plateKey(string $plate): string
    {
        return preg_replace('/[^A-Z0-9]/', '', VehicleService::normalizePlate($plate)) ?? '';
    }
}
