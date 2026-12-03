<?php

declare(strict_types=1);

namespace Modules\CustomFields\Domain\Enums;

/**
 * Data types of a custom field.
 */
enum CustomFieldType: string
{
    case Text = 'text';
    case Number = 'number';
    case Date = 'date';
    case Boolean = 'boolean';
    case Select = 'select';
    case Multiselect = 'multiselect';
    case Formula = 'formula';
    case EntityReference = 'entity_reference';

    public function isComputed(): bool
    {
        return $this === self::Formula;
    }

    public function isNumeric(): bool
    {
        return $this === self::Number || $this === self::Formula;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
