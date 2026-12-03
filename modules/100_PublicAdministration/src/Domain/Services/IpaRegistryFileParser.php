<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

/**
 * Reads the open data file of the IPA registry (Indice delle Pubbliche Amministrazioni, "servizi di fatturazione elettronica" / "unità organizzative"): a text file
 * with a header row, delimited by tab, semicolon or comma. The columns are recognised by name (case, spaces and underscores are ignored), so the
 * exports published by AgID over time load the same way.
 */
final class IpaRegistryFileParser
{
    private const array COLUMNS = [
        'office_code' => ['coduniou', 'coduniuo', 'codiceuniou', 'codiceuniuo', 'codiceunivocoufficio', 'codiceufficio', 'coduniouff', 'codunioufe'],
        'office_name' => ['desou', 'desuniou', 'nomeufficio', 'denominazioneufficio', 'descrizioneufficio'],
        'administration_code' => ['codamm', 'codiceamministrazione', 'codiceipa'],
        'administration_name' => ['desamm', 'denominazioneente', 'denominazioneamministrazione', 'ente'],
        'fiscal_code' => ['cf', 'codicefiscale', 'codicefiscaleente'],
        'city' => ['comune', 'citta'],
        'province' => ['provincia', 'siglaprovincia'],
        'pec' => ['pec', 'mailpec', 'indirizzopec', 'mail1'],
        'active_flag' => ['servizioattivo', 'fatturazioneattiva', 'attivo', 'servfeattivo'],
        'termination_date' => ['dtcessazione', 'datacessazione', 'dtfine', 'datafine'],
        'split_payment' => ['scissionepagamenti', 'splitpayment', 'soggettoasplit'],
        'healthcare' => ['sanitario', 'ssn', 'enteasl', 'tipologiasanitaria'],
    ];

    /**
     * @param  iterable<string>  $lines  the lines of the file, header first
     * @return list<array{office_code: string, office_name: ?string, administration_code: ?string, administration_name: ?string, fiscal_code: ?string, city: ?string, province: ?string, pec: ?string, status: string, e_invoicing_active: bool, split_payment_applicable: ?bool, is_healthcare: bool}>
     */
    public function parse(iterable $lines): array
    {
        $delimiter = null;
        $map = null;
        $rows = [];

        foreach ($lines as $line) {
            $line = rtrim((string) $line, "\r\n");

            if (trim($line) === '') {
                continue;
            }

            $line = ltrim($line, "\xEF\xBB\xBF");
            $delimiter ??= $this->delimiterOf($line);
            $cells = str_getcsv($line, $delimiter, '"', '');

            if ($map === null) {
                $map = $this->headerMap($cells);

                if (! isset($map['office_code'])) {
                    return [];
                }

                continue;
            }

            $row = $this->row($cells, $map);

            if ($row !== null) {
                $rows[$row['office_code']] = $row;
            }
        }

        return array_values($rows);
    }

    private function delimiterOf(string $header): string
    {
        $best = "\t";
        $count = -1;

        foreach (["\t", ';', ','] as $candidate) {
            $found = substr_count($header, $candidate);

            if ($found > $count) {
                $best = $candidate;
                $count = $found;
            }
        }

        return $best;
    }

    /**
     * @param  list<string|null>  $header
     * @return array<string, int>
     */
    private function headerMap(array $header): array
    {
        $map = [];

        foreach ($header as $index => $name) {
            $normalized = (string) preg_replace('/[^a-z0-9]/', '', strtolower((string) $name));

            foreach (self::COLUMNS as $field => $aliases) {
                if (! isset($map[$field]) && in_array($normalized, $aliases, true)) {
                    $map[$field] = $index;
                }
            }
        }

        return $map;
    }

    /**
     * @param  list<string|null>  $cells
     * @param  array<string, int>  $map
     * @return array{office_code: string, office_name: ?string, administration_code: ?string, administration_name: ?string, fiscal_code: ?string, city: ?string, province: ?string, pec: ?string, status: string, e_invoicing_active: bool, split_payment_applicable: ?bool, is_healthcare: bool}|null
     */
    private function row(array $cells, array $map): ?array
    {
        $get = static fn (string $field): ?string => isset($map[$field]) && isset($cells[$map[$field]]) && trim((string) $cells[$map[$field]]) !== '' ? trim((string) $cells[$map[$field]]) : null;
        $code = PaCodeValidator::normalize($get('office_code'));

        if (! PaCodeValidator::isValidIpaCode($code)) {
            return null;
        }

        $terminated = $get('termination_date') !== null;
        $active = $get('active_flag');

        return [
            'office_code' => $code,
            'office_name' => $get('office_name'),
            'administration_code' => $get('administration_code'),
            'administration_name' => $get('administration_name'),
            'fiscal_code' => $get('fiscal_code') !== null ? strtoupper((string) $get('fiscal_code')) : null,
            'city' => $get('city'),
            'province' => $get('province') !== null ? strtoupper(substr((string) $get('province'), 0, 2)) : null,
            'pec' => $get('pec'),
            'status' => $terminated ? 'inactive' : 'active',
            'e_invoicing_active' => $active === null || ! in_array(strtolower($active), ['no', 'n', '0', 'false'], true),
            'split_payment_applicable' => $this->flag($get('split_payment')),
            'is_healthcare' => $this->flag($get('healthcare')) === true,
        ];
    }

    private function flag(?string $value): ?bool
    {
        if ($value === null) {
            return null;
        }

        return in_array(strtolower($value), ['si', 'sì', 's', 'yes', 'y', '1', 'true'], true);
    }
}
