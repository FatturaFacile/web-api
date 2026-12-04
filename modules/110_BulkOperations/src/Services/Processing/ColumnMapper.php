<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Services\BulkMessages;

/**
 * Suggests which entity field each file column carries, by comparing the header with the technical field name and with the field label in
 * every supported language (so a file exported from the template in any language maps without manual work).
 */
final class ColumnMapper
{
    public function __construct(private readonly BulkMessages $messages) {}

    /**
     * @param  list<string>  $headers
     * @return array<string, string|null> header => field
     */
    public function suggest(BulkEntityDefinition $entity, array $headers): array
    {
        $index = [];

        foreach ($entity->fields as $field) {
            foreach ($this->messages->fieldAliases($field->name) as $alias) {
                $index[$this->key($alias)] ??= $field->name;
            }
        }

        $used = [];
        $mapping = [];

        foreach ($headers as $header) {
            $field = $index[$this->key($header)] ?? null;

            if ($field !== null && isset($used[$field])) {
                $field = null;
            }

            if ($field !== null) {
                $used[$field] = true;
            }

            $mapping[$header] = $field;
        }

        return $mapping;
    }

    private function key(string $value): string
    {
        return (string) preg_replace('/[^\p{L}\p{N}]+/u', '', mb_strtolower(trim($value)));
    }
}
