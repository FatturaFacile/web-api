<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Parsers\FormatDetector;
use Modules\UniversalBankStatementImporter\Domain\Parsers\TabularGridReader;
use Modules\UniversalBankStatementImporter\Domain\Support\DateParser;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;

/**
 * Feeds the visual column mapper: the raw rows of an uploaded CSV or spreadsheet exactly as the engine reads them (detected delimiter and encoding), and
 * a proposal of the header row, the date format and the column of each statement field.
 */
final class GridInspector
{
    public const int SAMPLE_ROWS = 40;

    /** Words that identify a statement field in the header of an export (lower case, German, Italian, French, English). */
    private const array KEYWORDS = [
        'booking_date' => ['buchungsdatum', 'datum', 'date', 'data', 'transaction date', 'transaktionsdatum', 'data operazione', 'completed'],
        'value_date' => ['valuta', 'valuta date', 'value date', 'valutadatum', 'data valuta', 'date de valeur', 'available'],
        'amount' => ['betrag', 'amount', 'importo', 'montant', 'net', 'netto'],
        'debit_amount' => ['soll', 'debit', 'belastung', 'dare', 'débit', 'paid out', 'addebito'],
        'credit_amount' => ['haben', 'credit', 'gutschrift', 'avere', 'crédit', 'paid in', 'accredito'],
        'sign' => ['soll/haben', 'dc', 'd/c', 'segno', 'sign', 'cr/dr', 'type'],
        'currency' => ['währung', 'currency', 'divisa', 'devise', 'valuta'],
        'description' => ['beschreibung', 'buchungstext', 'verwendungszweck', 'description', 'descrizione', 'causale', 'libellé', 'details', 'memo'],
        'reference' => ['referenz', 'reference', 'riferimento', 'référence', 'id', 'transaktions-id', 'transaction id'],
        'counterparty_name' => ['name', 'empfänger', 'auftraggeber', 'beneficiary', 'payee', 'controparte', 'merchant'],
        'counterparty_iban' => ['iban'],
        'fee_amount' => ['gebühr', 'fee', 'commissione', 'commission', 'frais', 'spese'],
        'original_amount' => ['originalbetrag', 'original amount', 'importo originale', 'montant d\'origine', 'gross', 'brutto'],
        'original_currency' => ['originalwährung', 'original currency', 'divisa originale'],
        'exchange_rate' => ['kurs', 'exchange rate', 'tasso', 'taux de change', 'wechselkurs'],
    ];

    public function __construct(private readonly FormatDetector $detector, private readonly TabularGridReader $reader) {}

    /**
     * @param  array<string, mixed>  $configOverride
     * @return array{format: string, tabular: bool, delimiter: string|null, encoding: string|null, total_rows: int, column_count: int, rows: list<list<string>>, suggested: array<string, mixed>}
     *
     * @throws StatementParseException
     */
    public function inspect(string $content, string $fileName, array $configOverride = []): array
    {
        $format = $this->detector->detect($content, $fileName);

        if (! $format->isTabular()) {
            return ['format' => $format->value, 'tabular' => false, 'delimiter' => null, 'encoding' => null, 'total_rows' => 0, 'column_count' => 0, 'rows' => [], 'suggested' => []];
        }

        $config = ParserConfig::fromArray($configOverride);
        $grid = $this->reader->read($content, $config);
        $rows = array_map(static fn (array $row): array => array_map(TabularGridReader::cellText(...), $row), $grid['rows']);
        $columns = $rows === [] ? 0 : max(array_map('count', $rows));
        $header = $this->guessHeaderRow($rows);

        return [
            'format' => $format->value,
            'tabular' => true,
            'delimiter' => $grid['delimiter'],
            'encoding' => $grid['encoding'],
            'total_rows' => count($rows),
            'column_count' => $columns,
            'rows' => array_slice($rows, 0, self::SAMPLE_ROWS),
            'suggested' => [
                'header_row_index' => $header,
                'date_format' => $this->guessDateFormat($rows, $header),
                'column_mappings' => $header >= 0 ? $this->guessColumns($rows[$header] ?? []) : [],
            ],
        ];
    }

    /**
     * The first row with several filled cells, mostly text, followed by a row with more digits.
     *
     * @param  list<list<string>>  $rows
     */
    private function guessHeaderRow(array $rows): int
    {
        foreach (array_slice($rows, 0, 20, true) as $index => $row) {
            $filled = array_values(array_filter($row, static fn (string $cell): bool => trim($cell) !== ''));

            if (count($filled) < 3) {
                continue;
            }

            $textual = count(array_filter($filled, static fn (string $cell): bool => preg_match('/\p{L}/u', $cell) === 1 && preg_match('/^\d{1,4}[.\/-]\d{1,2}[.\/-]\d{2,4}/', $cell) !== 1));

            if ($textual >= (int) ceil(count($filled) * 0.7)) {
                return (int) $index;
            }
        }

        return -1;
    }

    /**
     * @param  list<list<string>>  $rows
     */
    private function guessDateFormat(array $rows, int $header): string
    {
        $samples = [];

        foreach (array_slice($rows, $header + 1, 30) as $row) {
            foreach ($row as $cell) {
                if (preg_match('/^\d{1,4}[.\/-]\d{1,2}[.\/-]\d{2,4}(?:[ T].*)?$/', trim($cell)) === 1) {
                    $samples[] = trim($cell);
                }
            }
        }

        foreach (['dd.MM.yyyy', 'dd/MM/yyyy', 'yyyy-MM-dd', 'MM/dd/yyyy', 'dd-MM-yyyy'] as $format) {
            if ($samples !== [] && count(array_filter($samples, static function (string $sample) use ($format): bool {
                try {
                    DateParser::parse($sample, $format);

                    return true;
                } catch (StatementParseException) {
                    return false;
                }
            })) === count($samples)) {
                return $format;
            }
        }

        return 'auto';
    }

    /**
     * @param  list<string>  $header
     * @return array<string, string>
     */
    private function guessColumns(array $header): array
    {
        $mapping = [];

        foreach (self::KEYWORDS as $field => $keywords) {
            foreach ($header as $title) {
                $normalized = mb_strtolower(trim($title));

                if ($normalized === '' || in_array($title, $mapping, true)) {
                    continue;
                }

                foreach ($keywords as $keyword) {
                    if ($normalized === $keyword || str_contains($normalized, $keyword)) {
                        $mapping[$field] = $title;
                        break 2;
                    }
                }
            }
        }

        return $mapping;
    }
}
