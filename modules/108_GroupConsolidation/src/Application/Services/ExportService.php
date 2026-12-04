<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use App\Services\Security\CsvFormulaNeutralizer;
use Modules\GroupConsolidation\Application\Queries\MatrixQueries;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;
use RuntimeException;
use XMLWriter;

/**
 * Exports of the consolidation package: the worksheet and the statements as an Excel workbook, the final balances and the statements as an XBRL instance.
 *
 * The XBRL instance uses an extension namespace of its own (urn:fatturafacile:consolidation:1) with one fact per group account: it has to be mapped to the
 * taxonomy of the filing (Italian OIC / Swiss FER) before it is submitted to a registry, the instance does not reference one.
 */
final readonly class ExportService
{
    public const string XbrlNamespace = 'urn:fatturafacile:consolidation:1';

    public function __construct(
        private PerimeterGuard $guard,
        private MatrixQueries $queries,
        private ConsolidationDictionary $dictionary,
        private StoredState $state,
    ) {}

    /**
     * @return array{filename: string, content: string, mime: string}
     */
    public function xlsx(string $perimeterId): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $matrix = $this->queries->matrix($perimeterId);
        $statements = $this->queries->statements($perimeterId);
        $locale = app()->getLocale();

        $path = tempnam(sys_get_temp_dir(), 'cons');

        if ($path === false) {
            throw new RuntimeException('A temporary file for the consolidation export could not be created.');
        }

        try {
            $writer = new Writer;
            $writer->openToFile($path);

            $writer->getCurrentSheet()->setName($this->sheet('CONS.EXPORT.SHEET_MATRIX', 'Matrix', $locale));
            $header = [$this->dictionary->text('CONS.EXPORT.ACCOUNT', $locale)];

            foreach ($matrix['columns'] as $column) {
                $header[] = $column['label'] ?? $this->dictionary->text('CONS.COL.'.strtoupper((string) $column['type']), $locale);
            }

            $writer->addRow(Row::fromValues($header));

            foreach ($matrix['rows'] as $row) {
                $values = [$row['account_code'].' '.$this->rowLabel($row, $locale)];

                foreach ($matrix['columns'] as $column) {
                    $values[] = (float) $row['cells'][$column['key']];
                }

                $writer->addRow(Row::fromValues($this->safe($values)));
            }

            $this->statementSheet($writer, $this->sheet('CONS.EXPORT.SHEET_BALANCE_SHEET', 'Balance sheet', $locale), $statements['balance_sheet']['rows'], $locale);
            $this->statementSheet($writer, $this->sheet('CONS.EXPORT.SHEET_INCOME_STATEMENT', 'Income statement', $locale), $statements['income_statement']['rows'], $locale);

            if ($statements['cash_flow']['available']) {
                $this->statementSheet($writer, $this->sheet('CONS.EXPORT.SHEET_CASH_FLOW', 'Cash flow', $locale), $statements['cash_flow']['rows'], $locale);
            }

            $writer->addNewSheetAndMakeItCurrent()->setName($this->sheet('CONS.EXPORT.SHEET_JOURNALS', 'Journals', $locale));
            $writer->addRow(Row::fromValues([
                $this->dictionary->text('CONS.EXPORT.JOURNAL_NUMBER', $locale),
                $this->dictionary->text('CONS.EXPORT.PHASE', $locale),
                $this->dictionary->text('CONS.EXPORT.DESCRIPTION', $locale),
                $this->dictionary->text('CONS.EXPORT.ACCOUNT', $locale),
                $this->dictionary->text('CONS.EXPORT.DEBIT', $locale),
                $this->dictionary->text('CONS.EXPORT.CREDIT', $locale),
                $this->dictionary->text('CONS.EXPORT.FORMULA', $locale),
            ]));

            foreach ($this->state->journals($perimeter) as $journal) {
                foreach ($journal->lines as $line) {
                    $writer->addRow(Row::fromValues($this->safe([
                        $journal->number,
                        $this->dictionary->text('CONS.ENUM.PHASE.'.strtoupper($journal->phase->value), $locale),
                        $journal->description,
                        $line->account_code.' '.$this->dictionary->accountName($line->account_code, $locale),
                        (float) $line->debit,
                        (float) $line->credit,
                        (string) $line->formula,
                    ])));
                }
            }

            $writer->close();

            return [
                'filename' => $this->filename($perimeter, 'xlsx'),
                'content' => (string) file_get_contents($path),
                'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
            ];
        } finally {
            @unlink($path);
        }
    }

    /**
     * @return array{filename: string, content: string, mime: string}
     */
    public function xbrl(string $perimeterId): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $matrix = $this->queries->matrix($perimeterId);
        $statements = $this->queries->statements($perimeterId);

        if ($matrix['rows'] === []) {
            throw GroupConsolidationException::conflict('consolidation_not_executed');
        }

        $currency = $perimeter->presentation_currency;
        $writer = new XMLWriter;
        $writer->openMemory();
        $writer->setIndent(true);
        $writer->startDocument('1.0', 'UTF-8');
        $writer->startElement('xbrli:xbrl');
        $writer->writeAttribute('xmlns:xbrli', 'http://www.xbrl.org/2003/instance');
        $writer->writeAttribute('xmlns:iso4217', 'http://www.xbrl.org/2003/iso4217');
        $writer->writeAttribute('xmlns:cons', self::XbrlNamespace);

        $writer->startElement('xbrli:context');
        $writer->writeAttribute('id', 'instant');
        $this->entity($writer, $perimeter);
        $writer->startElement('xbrli:period');
        $writer->writeElement('xbrli:instant', $perimeter->period_end->toDateString());
        $writer->endElement();
        $writer->endElement();

        $writer->startElement('xbrli:context');
        $writer->writeAttribute('id', 'duration');
        $this->entity($writer, $perimeter);
        $writer->startElement('xbrli:period');
        $writer->writeElement('xbrli:startDate', $perimeter->period_start->toDateString());
        $writer->writeElement('xbrli:endDate', $perimeter->period_end->toDateString());
        $writer->endElement();
        $writer->endElement();

        $writer->startElement('xbrli:unit');
        $writer->writeAttribute('id', 'u'.$currency);
        $writer->writeElement('xbrli:measure', 'iso4217:'.$currency);
        $writer->endElement();

        $writer->writeElement('cons:AccountingStandard', $perimeter->accounting_standard->value);
        $writer->writeElement('cons:PresentationCurrency', $currency);

        foreach ($matrix['rows'] as $row) {
            $balance = (string) $row['cells']['final'];

            if (Dec::isZero($balance)) {
                continue;
            }

            $this->fact($writer, 'Account'.$row['account_code'], $balance, in_array($row['nature'], ['revenue', 'expense'], true) ? 'duration' : 'instant', $currency);
        }

        $this->fact($writer, 'TotalAssets', (string) $statements['balance_sheet']['total_assets'], 'instant', $currency);
        $this->fact($writer, 'TotalLiabilitiesAndEquity', (string) $statements['balance_sheet']['total_liabilities_equity'], 'instant', $currency);
        $this->fact($writer, 'ConsolidatedNetIncome', (string) $statements['income_statement']['net_income'], 'duration', $currency);
        $this->fact($writer, 'NetIncomeAttributableToNonControllingInterests', (string) $statements['income_statement']['net_income_nci'], 'duration', $currency);
        $this->fact($writer, 'NetIncomeAttributableToOwnersOfTheParent', (string) $statements['income_statement']['net_income_group'], 'duration', $currency);

        $writer->endElement();
        $writer->endDocument();

        return ['filename' => $this->filename($perimeter, 'xbrl'), 'content' => $writer->outputMemory(), 'mime' => 'application/xml'];
    }

    /**
     * Worksheet name: the text of the key without the characters Excel forbids, 31 characters at most; the fallback when the key has no text yet.
     */
    private function sheet(string $key, string $fallback, string $locale): string
    {
        $text = $this->dictionary->text($key, $locale);
        $text = $text === $key ? $fallback : $text;

        return mb_substr((string) preg_replace('/[\\\\\/\?\*\[\]:]/', '-', $text), 0, 31);
    }

    /**
     * @param  array<string, mixed>  $row
     */
    private function rowLabel(array $row, string $locale): string
    {
        return $row['label_key'] !== null ? $this->dictionary->text((string) $row['label_key'], $locale) : (string) $row['account_name'];
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function statementSheet(Writer $writer, string $name, array $rows, string $locale): void
    {
        $writer->addNewSheetAndMakeItCurrent()->setName($name);

        foreach ($rows as $row) {
            $label = $row['label_key'] !== null ? $this->dictionary->text((string) $row['label_key'], $locale) : (string) ($row['label'] ?? '');
            $writer->addRow(Row::fromValues($this->safe([str_repeat('  ', (int) $row['level']).$label, (float) $row['amount']])));
        }
    }

    /**
     * @param  list<mixed>  $values
     * @return list<mixed>
     */
    private function safe(array $values): array
    {
        return array_map(static fn (mixed $value): mixed => is_string($value) ? CsvFormulaNeutralizer::neutralize($value) : $value, $values);
    }

    private function entity(XMLWriter $writer, ConsPerimeter $perimeter): void
    {
        $writer->startElement('xbrli:entity');
        $writer->startElement('xbrli:identifier');
        $writer->writeAttribute('scheme', self::XbrlNamespace);
        $writer->text((string) ($perimeter->holding_tenant_id ?? $perimeter->tenant_id));
        $writer->endElement();
        $writer->endElement();
    }

    private function fact(XMLWriter $writer, string $name, string $value, string $context, string $currency): void
    {
        $writer->startElement('cons:'.$name);
        $writer->writeAttribute('contextRef', $context);
        $writer->writeAttribute('unitRef', 'u'.$currency);
        $writer->writeAttribute('decimals', '2');
        $writer->text(bcadd($value, '0', 2));
        $writer->endElement();
    }

    private function filename(ConsPerimeter $perimeter, string $extension): string
    {
        return 'consolidation-'.preg_replace('/[^A-Za-z0-9_-]+/', '-', $perimeter->code).'-'.$perimeter->fiscal_year.'.'.$extension;
    }
}
