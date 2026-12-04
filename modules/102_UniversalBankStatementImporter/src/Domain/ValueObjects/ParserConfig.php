<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\ValueObjects;

use Modules\UniversalBankStatementImporter\Domain\Enums\AmountMode;

/**
 * Reader settings of a profile (the `parser_config` JSON of bank_import_profiles). Only the tabular formats use every field; the QIF reader takes the
 * date format and the default currency.
 */
final readonly class ParserConfig
{
    public const array FIELDS = [
        'booking_date', 'value_date', 'amount', 'debit_amount', 'credit_amount', 'sign', 'currency', 'description', 'reference',
        'counterparty_name', 'counterparty_iban', 'fee_amount', 'original_amount', 'original_currency', 'exchange_rate',
    ];

    public const array ENCODINGS = ['auto', 'UTF-8', 'ISO-8859-1', 'Windows-1252'];

    public const array DELIMITERS = ['auto', ',', ';', "\t", '|'];

    /**
     * @param  array<string, string|int>  $columnMappings  Statement field => header name (alternatives separated by `|`, the first one present wins) or
     *                                                     zero based column index.
     * @param  bool  $invertSign  The file shows outflows as positive amounts (card statements): the single amount column is negated.
     * @param  string  $feeMode  `net_in_amount`: the amount column is what the account received or paid; `gross_in_amount`: the amount column is before the
     *                           fee, which the engine deducts (a credit of 100 with fee 1.50 books 98.50, a debit of -100 with fee 1 books -101).
     * @param  array{credit: list<string>, debit: list<string>}  $signValues  Markers of the sign column, compared case insensitively.
     */
    public function __construct(
        public string $encoding = 'auto',
        public string $delimiter = 'auto',
        public string $enclosure = '"',
        public string $escape = '\\',
        public int $headerRowIndex = 0,
        public int $skipFooterRows = 0,
        public string $dateFormat = 'auto',
        public ?string $decimalSeparator = null,
        public ?string $thousandsSeparator = null,
        public AmountMode $amountMode = AmountMode::SINGLE_SIGNED,
        public array $columnMappings = [],
        public array $signValues = ['credit' => ['C', 'CR', 'CRDT', 'CREDIT', '+', 'H'], 'debit' => ['D', 'DR', 'DBIT', 'DEBIT', '-', 'S']],
        public string $feeMode = 'net_in_amount',
        public ?string $currency = null,
        public ?string $openingBalanceCell = null,
        public ?string $closingBalanceCell = null,
        public int $sheetIndex = 0,
        public ?string $skipRowPattern = null,
        public bool $invertSign = false,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        $defaults = new self;
        $mappings = [];

        foreach ((array) ($data['column_mappings'] ?? []) as $field => $column) {
            if (in_array($field, self::FIELDS, true) && ($column !== null && $column !== '')) {
                $mappings[$field] = is_int($column) ? $column : (string) $column;
            }
        }

        $sign = (array) ($data['sign_values'] ?? []);

        return new self(
            encoding: self::pick($data['encoding'] ?? null, self::ENCODINGS, $defaults->encoding),
            delimiter: self::pick($data['delimiter'] ?? null, self::DELIMITERS, $defaults->delimiter),
            enclosure: self::char($data['enclosure'] ?? null, $defaults->enclosure),
            escape: self::char($data['escape'] ?? null, $defaults->escape),
            headerRowIndex: max(-1, (int) ($data['header_row_index'] ?? $defaults->headerRowIndex)),
            skipFooterRows: max(0, (int) ($data['skip_footer_rows'] ?? 0)),
            dateFormat: is_string($data['date_format'] ?? null) && $data['date_format'] !== '' ? $data['date_format'] : $defaults->dateFormat,
            decimalSeparator: self::separator($data['decimal_separator'] ?? null),
            thousandsSeparator: self::separator($data['thousands_separator'] ?? null),
            amountMode: AmountMode::tryFrom((string) ($data['amount_mode'] ?? '')) ?? $defaults->amountMode,
            columnMappings: $mappings,
            signValues: [
                'credit' => self::markers($sign['credit'] ?? null, $defaults->signValues['credit']),
                'debit' => self::markers($sign['debit'] ?? null, $defaults->signValues['debit']),
            ],
            feeMode: ($data['fee_mode'] ?? null) === 'gross_in_amount' ? 'gross_in_amount' : 'net_in_amount',
            currency: is_string($data['currency'] ?? null) && $data['currency'] !== '' ? strtoupper($data['currency']) : null,
            openingBalanceCell: is_string($data['opening_balance_cell'] ?? null) && $data['opening_balance_cell'] !== '' ? strtoupper($data['opening_balance_cell']) : null,
            closingBalanceCell: is_string($data['closing_balance_cell'] ?? null) && $data['closing_balance_cell'] !== '' ? strtoupper($data['closing_balance_cell']) : null,
            sheetIndex: max(0, (int) ($data['sheet_index'] ?? 0)),
            skipRowPattern: is_string($data['skip_row_pattern'] ?? null) && $data['skip_row_pattern'] !== '' ? $data['skip_row_pattern'] : null,
            invertSign: (bool) ($data['invert_sign'] ?? false),
        );
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'encoding' => $this->encoding,
            'delimiter' => $this->delimiter,
            'enclosure' => $this->enclosure,
            'escape' => $this->escape,
            'header_row_index' => $this->headerRowIndex,
            'skip_footer_rows' => $this->skipFooterRows,
            'date_format' => $this->dateFormat,
            'decimal_separator' => $this->decimalSeparator,
            'thousands_separator' => $this->thousandsSeparator,
            'amount_mode' => $this->amountMode->value,
            'column_mappings' => $this->columnMappings,
            'sign_values' => $this->signValues,
            'fee_mode' => $this->feeMode,
            'currency' => $this->currency,
            'opening_balance_cell' => $this->openingBalanceCell,
            'closing_balance_cell' => $this->closingBalanceCell,
            'sheet_index' => $this->sheetIndex,
            'skip_row_pattern' => $this->skipRowPattern,
            'invert_sign' => $this->invertSign,
        ];
    }

    /**
     * @param  list<string>  $allowed
     */
    private static function pick(mixed $value, array $allowed, string $default): string
    {
        return is_string($value) && in_array($value, $allowed, true) ? $value : $default;
    }

    private static function char(mixed $value, string $default): string
    {
        return is_string($value) && $value !== '' ? mb_substr($value, 0, 1) : $default;
    }

    private static function separator(mixed $value): ?string
    {
        return is_string($value) && $value !== '' ? ($value === 'space' ? ' ' : mb_substr($value, 0, 1)) : null;
    }

    /**
     * @param  list<string>  $default
     * @return list<string>
     */
    private static function markers(mixed $value, array $default): array
    {
        if (! is_array($value) || $value === []) {
            return $default;
        }

        return array_values(array_map(static fn (mixed $marker): string => strtoupper(trim((string) $marker)), $value));
    }
}
