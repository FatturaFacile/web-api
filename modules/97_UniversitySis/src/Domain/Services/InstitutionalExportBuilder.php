<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use XMLWriter;

/**
 * Builders of the institutional files of the registrar office, from plain arrays: the ANS-MUR national student registry (XML) and the Agenzia delle Entrate
 * 730 precompilato university expenses (CSV and XML) for Italy, the SIUS / SHIS UST-BFS student statistics (semicolon CSV) and the CIU / FHV intercantonal
 * invoice (grouped by debtor canton) for Switzerland. The layouts follow the public technical specifications of the authorities; the institution code and
 * the destination channel are configured by the registrar office.
 */
final class InstitutionalExportBuilder
{
    /**
     * @param  list<array<string, mixed>>  $students  Keys: matricola, fiscal_code, last_name, first_name, birth_date, program_code, ministerial_class, cohort_year, study_year, status, credits, enrolled, fees_paid.
     */
    public function ansMurXml(string $institutionCode, string $academicYear, array $students): string
    {
        $xml = new XMLWriter;
        $xml->openMemory();
        $xml->setIndent(true);
        $xml->startDocument('1.0', 'UTF-8');
        $xml->startElement('AnagrafeNazionaleStudenti');
        $xml->writeAttribute('annoAccademico', $academicYear);
        $xml->writeAttribute('codiceAteneo', $institutionCode);
        $xml->writeAttribute('totaleStudenti', (string) count($students));

        foreach ($students as $student) {
            $xml->startElement('Studente');
            $xml->writeElement('Matricola', (string) $student['matricola']);
            $xml->writeElement('CodiceFiscale', (string) ($student['fiscal_code'] ?? ''));
            $xml->writeElement('Cognome', (string) $student['last_name']);
            $xml->writeElement('Nome', (string) $student['first_name']);
            $xml->writeElement('DataNascita', (string) ($student['birth_date'] ?? ''));
            $xml->startElement('CorsoDiStudio');
            $xml->writeAttribute('codice', (string) $student['program_code']);
            $xml->writeAttribute('classe', (string) ($student['ministerial_class'] ?? ''));
            $xml->writeElement('AnnoCoorte', (string) $student['cohort_year']);
            $xml->writeElement('AnnoDiCorso', (string) $student['study_year']);
            $xml->writeElement('StatoCarriera', (string) $student['status']);
            $xml->writeElement('CfuConseguiti', (string) $student['credits']);
            $xml->writeElement('IscrittoAnnoAccademico', ($student['enrolled'] ?? false) ? 'S' : 'N');
            $xml->writeElement('ImportoVersato', number_format((float) ($student['fees_paid'] ?? 0), 2, '.', ''));
            $xml->endElement();
            $xml->endElement();
        }

        $xml->endElement();
        $xml->endDocument();

        return $xml->outputMemory();
    }

    /**
     * University expenses paid in the tax year, per payer, for the 730 precompilato.
     *
     * @param  list<array{student_fiscal_code: string, payer_fiscal_code: string|null, iuv: string|null, paid_on: string, amount: float, component: string}>  $payments
     * @return array{csv: string, xml: string, total: float, rows: int}
     */
    public function precompilato730(string $institutionFiscalCode, int $taxYear, array $payments): array
    {
        $csv = $this->csvLine(['anno_imposta', 'codice_fiscale_studente', 'codice_fiscale_pagante', 'codice_spesa', 'data_pagamento', 'importo', 'identificativo_pagamento'], ',');
        $xml = new XMLWriter;
        $xml->openMemory();
        $xml->setIndent(true);
        $xml->startDocument('1.0', 'UTF-8');
        $xml->startElement('SpeseIstruzioneUniversitaria');
        $xml->writeAttribute('annoImposta', (string) $taxYear);
        $xml->writeAttribute('codiceFiscaleEnte', $institutionFiscalCode);
        $total = 0.0;

        foreach ($payments as $payment) {
            $payer = $payment['payer_fiscal_code'] ?? $payment['student_fiscal_code'];
            $csv .= $this->csvLine([$taxYear, $payment['student_fiscal_code'], $payer, 'SPESE_ISTRUZIONE_UNIVERSITARIA', $payment['paid_on'], number_format($payment['amount'], 2, '.', ''), $payment['iuv'] ?? ''], ',');
            $xml->startElement('Spesa');
            $xml->writeElement('CodiceFiscaleStudente', $payment['student_fiscal_code']);
            $xml->writeElement('CodiceFiscalePagante', $payer);
            $xml->writeElement('TipoSpesa', 'SPESE_ISTRUZIONE_UNIVERSITARIA');
            $xml->writeElement('DataPagamento', $payment['paid_on']);
            $xml->writeElement('Importo', number_format($payment['amount'], 2, '.', ''));
            $xml->writeElement('IdentificativoPagamento', $payment['iuv'] ?? '');
            $xml->endElement();
            $total += $payment['amount'];
        }

        $xml->writeElement('TotaleImporto', number_format($total, 2, '.', ''));
        $xml->endElement();
        $xml->endDocument();

        return ['csv' => $csv, 'xml' => $xml->outputMemory(), 'total' => round($total, 2), 'rows' => count($payments)];
    }

    /**
     * @param  list<array<string, mixed>>  $students  Keys: federal_id, matricola, birth_date, program_code, sius_code, level, cohort_year, status, credits, canton_of_origin, domicile_country.
     */
    public function siusShisCsv(string $institutionCode, string $academicYear, array $students): string
    {
        $csv = $this->csvLine(['hochschule', 'studienjahr', 'ahv_bfs_id', 'matrikel', 'geburtsdatum', 'studiengang', 'sius_code', 'stufe', 'eintrittsjahr', 'status', 'ects', 'herkunftskanton', 'wohnsitzland'], ';');

        foreach ($students as $student) {
            $csv .= $this->csvLine([
                $institutionCode, $academicYear, $student['federal_id'] ?? '', $student['matricola'], $student['birth_date'] ?? '', $student['program_code'], $student['sius_code'] ?? '',
                $student['level'], $student['cohort_year'], $student['status'], $student['credits'], $student['canton_of_origin'] ?? '', $student['domicile_country'],
            ], ';');
        }

        return $csv;
    }

    /**
     * CIU / FHV intercantonal invoice: one invoice per debtor canton with a line per student.
     *
     * @param  list<array{canton: string, matricola: string, student: string, program: string, field_group: string, amount: float}>  $lines
     * @return array{academic_year: string, invoices: list<array{debtor_canton: string, lines: list<array<string, mixed>>, total: float}>, total: float}
     */
    public function ciuInvoice(string $academicYear, array $lines): array
    {
        $byCanton = [];

        foreach ($lines as $line) {
            $byCanton[$line['canton']][] = ['matricola' => $line['matricola'], 'student' => $line['student'], 'program' => $line['program'], 'field_group' => $line['field_group'], 'amount' => round($line['amount'], 2)];
        }

        ksort($byCanton);
        $invoices = [];
        $grand = 0.0;

        foreach ($byCanton as $canton => $rows) {
            $total = round(array_sum(array_column($rows, 'amount')), 2);
            $invoices[] = ['debtor_canton' => (string) $canton, 'lines' => $rows, 'total' => $total];
            $grand += $total;
        }

        return ['academic_year' => $academicYear, 'invoices' => $invoices, 'total' => round($grand, 2)];
    }

    /**
     * @param  list<scalar|null>  $values
     */
    private function csvLine(array $values, string $separator): string
    {
        $cells = array_map(static function (mixed $value) use ($separator): string {
            $text = (string) ($value ?? '');

            return preg_match('/["\n\r'.preg_quote($separator, '/').']/', $text) === 1 ? '"'.str_replace('"', '""', $text).'"' : $text;
        }, $values);

        return implode($separator, $cells)."\n";
    }
}
