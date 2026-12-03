<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

use DateTimeImmutable;
use DateTimeInterface;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;

/**
 * Reads the dates of statement files. Profiles describe the format with the Java / Excel style tokens (`dd.MM.yyyy`, `MM/dd/yyyy`, `yyyy-MM-dd`,
 * `yyyy-MM-dd HH:mm:ss`, `yyyyMMdd`, `dd-MMM-yyyy`), `iso` (any ISO 8601 date or timestamp), `excel_serial` (days since 1899-12-30) or `auto`.
 * Everything is returned as `Y-m-d`; a date that does not exist (31.02.2026) is refused instead of rolling over.
 */
final class DateParser
{
    /** Formats tried by `auto`, day-first before month-first (the markets of the engine are Switzerland and Italy). */
    private const array AUTO_FORMATS = [
        'Y-m-d', 'Y-m-d H:i:s', 'Y-m-d\TH:i:s', 'd.m.Y', 'd.m.Y H:i:s', 'd/m/Y', 'd/m/Y H:i:s', 'd-m-Y', 'Ymd', 'd-M-Y', 'd M Y', 'j.n.Y', 'j/n/Y',
    ];

    /**
     * @throws StatementParseException when the value is not a date of the format
     */
    public static function parse(string|int|float|DateTimeInterface $value, string $format = 'auto'): string
    {
        if ($value instanceof DateTimeInterface) {
            return $value->format('Y-m-d');
        }

        if (is_int($value) || is_float($value)) {
            return self::fromSerial((float) $value);
        }

        $text = trim($value);

        if ($text === '') {
            throw new StatementParseException('invalid_date', ['value' => $value]);
        }

        if ($format === 'excel_serial' || (is_numeric($text) && $format === 'auto' && (float) $text > 20000 && (float) $text < 90000)) {
            if (! is_numeric($text)) {
                throw new StatementParseException('invalid_date', ['value' => $value]);
            }

            return self::fromSerial((float) $text);
        }

        if ($format === 'iso') {
            return self::fromIso($text);
        }

        if ($format === 'auto') {
            foreach (self::AUTO_FORMATS as $candidate) {
                $date = self::tryFormat($candidate, $text);

                if ($date !== null) {
                    return $date;
                }
            }

            return self::fromIso($text);
        }

        $date = self::tryFormat(self::toPhpFormat($format), $text);

        if ($date === null) {
            throw new StatementParseException('invalid_date', ['value' => $value]);
        }

        return $date;
    }

    /**
     * Java / Excel tokens to a PHP date format. `MM` is the month and `mm` the minutes.
     */
    public static function toPhpFormat(string $format): string
    {
        $map = ['yyyy' => 'Y', 'yy' => 'y', 'MMMM' => 'F', 'MMM' => 'M', 'MM' => 'm', 'M' => 'n', 'dd' => 'd', 'd' => 'j', 'HH' => 'H', 'H' => 'G', 'hh' => 'h', 'mm' => 'i', 'ss' => 's', 'a' => 'A'];

        return (string) preg_replace_callback(
            "/'([^']*)'|yyyy|yy|MMMM|MMM|MM|M|dd|d|HH|H|hh|mm|ss|a|./u",
            static function (array $m) use ($map): string {
                if (isset($m[1]) && $m[0][0] === "'") {
                    return addcslashes($m[1], 'A..Za..z');
                }

                return $map[$m[0]] ?? (ctype_alpha($m[0]) ? '\\'.$m[0] : $m[0]);
            },
            $format,
        );
    }

    private static function tryFormat(string $phpFormat, string $text): ?string
    {
        $date = DateTimeImmutable::createFromFormat('!'.$phpFormat, $text);
        $errors = DateTimeImmutable::getLastErrors();

        if ($date === false || ($errors !== false && ($errors['warning_count'] > 0 || $errors['error_count'] > 0))) {
            return null;
        }

        $year = (int) $date->format('Y');

        return $year < 1900 || $year > 2200 ? null : $date->format('Y-m-d');
    }

    private static function fromIso(string $text): string
    {
        if (preg_match('/^(\d{4})-(\d{2})-(\d{2})(?:[T ].*)?$/', $text, $m) === 1 && checkdate((int) $m[2], (int) $m[3], (int) $m[1])) {
            return $m[1].'-'.$m[2].'-'.$m[3];
        }

        throw new StatementParseException('invalid_date', ['value' => $text]);
    }

    private static function fromSerial(float $serial): string
    {
        if ($serial < 1 || $serial > 2958465) {
            throw new StatementParseException('invalid_date', ['value' => (string) $serial]);
        }

        return (new DateTimeImmutable('1899-12-30'))->modify('+'.(int) floor($serial).' days')->format('Y-m-d');
    }
}
