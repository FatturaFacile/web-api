<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Services;

use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Exceptions\SolarOmException;

/**
 * Normalises the anomalies of a radiometric report received as a JSON list or as CSV text (header row, comma or semicolon
 * separated) into the rows the import handler maps.
 */
final class ThermographyReportParser
{
    private const array Numeric = ['module_position_number', 'max_temp_c', 'delta_t_c', 'latitude', 'longitude'];

    private const array Columns = ['string_code', 'table_code', 'module_position_number', 'serial_number', 'defect_type', 'max_temp_c', 'delta_t_c', 'latitude', 'longitude', 'thermal_image_url', 'rgb_image_url'];

    /**
     * @param  list<array<string, mixed>>|null  $defects
     * @return list<array<string, mixed>>
     *
     * @throws SolarOmException thermography_report_empty, thermography_defect_type_invalid
     */
    public function parse(?array $defects, ?string $csv): array
    {
        $rows = $defects ?? ($csv !== null && trim($csv) !== '' ? $this->fromCsv($csv) : []);

        if ($rows === []) {
            throw SolarOmException::because('thermography_report_empty');
        }

        $parsed = [];

        foreach ($rows as $index => $row) {
            $type = DefectType::tryFrom((string) ($row['defect_type'] ?? ''));

            if ($type === null) {
                throw SolarOmException::because('thermography_defect_type_invalid', ['row' => $index + 1, 'value' => (string) ($row['defect_type'] ?? '')]);
            }

            $clean = ['defect_type' => $type->value];

            foreach (self::Columns as $column) {
                if ($column === 'defect_type') {
                    continue;
                }

                $value = $row[$column] ?? null;
                $value = is_string($value) ? trim($value) : $value;
                $clean[$column] = $value === '' || $value === null ? null : (in_array($column, self::Numeric, true) ? (is_numeric($value) ? $value + 0 : null) : (string) $value);
            }

            $parsed[] = $clean;
        }

        return $parsed;
    }

    /**
     * @return list<array<string, string>>
     */
    private function fromCsv(string $csv): array
    {
        $lines = preg_split('/\R/', trim($csv)) ?: [];
        $separator = substr_count((string) ($lines[0] ?? ''), ';') > substr_count((string) ($lines[0] ?? ''), ',') ? ';' : ',';
        $header = array_map(static fn (?string $name): string => strtolower(trim((string) $name)), str_getcsv((string) array_shift($lines), $separator, '"', ''));
        $rows = [];

        foreach ($lines as $line) {
            if (trim($line) === '') {
                continue;
            }

            $cells = str_getcsv($line, $separator, '"', '');
            $row = [];

            foreach ($header as $position => $name) {
                $row[$name] = (string) ($cells[$position] ?? '');
            }

            $rows[] = $row;
        }

        return $rows;
    }
}
