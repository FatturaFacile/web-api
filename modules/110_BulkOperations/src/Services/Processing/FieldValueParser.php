<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Carbon\CarbonImmutable;
use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Throwable;

/**
 * Converts the text of a cell to the typed value of its field (numbers in Swiss / Italian / English notation, booleans in the four
 * supported languages, dates in ISO or European notation, closed enum values) or reports why it cannot.
 */
final class FieldValueParser
{
    private const array TrueWords = ['1', 'true', 'yes', 'y', 'si', 'sì', 's', 'ja', 'j', 'oui', 'o', 'vero', 'x'];

    private const array FalseWords = ['0', 'false', 'no', 'n', 'nein', 'non', 'falso', 'f'];

    private const array DateFormats = ['Y-m-d', 'd.m.Y', 'd/m/Y', 'd-m-Y', 'Y/m/d', 'Y-m-d H:i:s', 'Y-m-d\TH:i:s'];

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    public function parse(BulkFieldDefinition $field, string $value): array
    {
        if ($field->maxLength !== null && mb_strlen($value) > $field->maxLength && $field->type !== BulkFieldType::Lookup) {
            return $this->fail('too_long', ['max' => $field->maxLength]);
        }

        return match ($field->type) {
            BulkFieldType::Integer => $this->integer($field, $value),
            BulkFieldType::Decimal => $this->decimal($field, $value),
            BulkFieldType::Boolean => $this->boolean($value),
            BulkFieldType::Date => $this->date($value),
            BulkFieldType::Enum => $this->enum($field, $value),
            BulkFieldType::Email => filter_var($value, FILTER_VALIDATE_EMAIL) === false ? $this->fail('invalid_email') : $this->ok($value),
            default => $this->ok($value),
        };
    }

    /**
     * Parses a number written with thousand separators ("1'234.50", "1.234,50", "1,234.50") to a canonical decimal string.
     */
    public function decimalString(string $value): ?string
    {
        $value = str_replace(["'", '’', ' ', "\u{00A0}"], '', trim($value));

        if ($value === '' || preg_match('/^[+-]?[0-9.,]+$/', $value) !== 1) {
            return null;
        }

        $comma = strrpos($value, ',');
        $dot = strrpos($value, '.');

        if ($comma !== false && $dot !== false) {
            $decimalSeparator = $comma > $dot ? ',' : '.';
            $thousand = $decimalSeparator === ',' ? '.' : ',';
            $value = str_replace($thousand, '', $value);
            $value = str_replace($decimalSeparator, '.', $value);
        } elseif ($comma !== false) {
            // "1,234,567" groups thousands, "12,5" is a decimal comma
            $value = substr_count($value, ',') > 1 ? str_replace(',', '', $value) : str_replace(',', '.', $value);
        } elseif (substr_count($value, '.') > 1) {
            $value = str_replace('.', '', $value);
        }

        return is_numeric($value) ? $value : null;
    }

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function integer(BulkFieldDefinition $field, string $value): array
    {
        $number = $this->decimalString($value);

        if ($number === null || (float) $number !== floor((float) $number)) {
            return $this->fail('invalid_number');
        }

        return $this->range($field, (float) $number, (int) $number);
    }

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function decimal(BulkFieldDefinition $field, string $value): array
    {
        $number = $this->decimalString($value);

        if ($number === null) {
            return $this->fail('invalid_number');
        }

        return $this->range($field, (float) $number, $number);
    }

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function range(BulkFieldDefinition $field, float $number, mixed $value): array
    {
        if (($field->min !== null && $number < $field->min) || ($field->max !== null && $number > $field->max)) {
            return $this->fail('out_of_range', ['min' => $field->min, 'max' => $field->max]);
        }

        return $this->ok($value);
    }

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function boolean(string $value): array
    {
        $word = mb_strtolower(trim($value));

        return match (true) {
            in_array($word, self::TrueWords, true) => $this->ok(true),
            in_array($word, self::FalseWords, true) => $this->ok(false),
            default => $this->fail('invalid_boolean'),
        };
    }

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function date(string $value): array
    {
        foreach (self::DateFormats as $format) {
            try {
                $date = CarbonImmutable::createFromFormat('!'.$format, trim($value));
            } catch (Throwable) {
                continue;
            }

            if ($date !== null && $date->format($format) === trim($value)) {
                return $this->ok($date->toDateString());
            }
        }

        return $this->fail('invalid_date');
    }

    /**
     * @return array{ok: true, value: mixed}|array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function enum(BulkFieldDefinition $field, string $value): array
    {
        foreach ($field->acceptedValues as $accepted) {
            if (mb_strtolower($accepted) === mb_strtolower(trim($value))) {
                return $this->ok($accepted);
            }
        }

        return $this->fail('invalid_enum', ['values' => implode(', ', $field->acceptedValues)]);
    }

    /**
     * @return array{ok: true, value: mixed}
     */
    private function ok(mixed $value): array
    {
        return ['ok' => true, 'value' => $value];
    }

    /**
     * @param  array<string, scalar|null>  $params
     * @return array{ok: false, code: string, params: array<string, scalar|null>}
     */
    private function fail(string $code, array $params = []): array
    {
        return ['ok' => false, 'code' => $code, 'params' => $params];
    }
}
