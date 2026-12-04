<?php

declare(strict_types=1);

namespace Modules\McpServer\Protocol;

/**
 * Validates tool arguments against the JSON Schema subset the tools declare: type, required, properties,
 * additionalProperties, enum, minimum, maximum, minLength, maxLength, minItems, maxItems, items, pattern and the
 * date / uuid formats. Returns human readable problems; an empty list means valid.
 */
final class SchemaValidator
{
    /**
     * @param  array<string, mixed>  $schema
     * @return list<string>
     */
    public function validate(mixed $value, array $schema, string $path = 'arguments'): array
    {
        $errors = [];
        $type = $schema['type'] ?? null;

        if ($type !== null && ! $this->matchesType($value, (string) $type)) {
            return ["$path must be of type $type"];
        }

        if (isset($schema['enum']) && is_array($schema['enum']) && ! in_array($value, $schema['enum'], true)) {
            $errors[] = "$path must be one of: ".implode(', ', array_map('strval', $schema['enum']));
        }

        if (is_string($value)) {
            $errors = [...$errors, ...$this->validateString($value, $schema, $path)];
        }

        if (is_int($value) || is_float($value)) {
            if (isset($schema['minimum']) && $value < $schema['minimum']) {
                $errors[] = "$path must be at least {$schema['minimum']}";
            }
            if (isset($schema['maximum']) && $value > $schema['maximum']) {
                $errors[] = "$path must be at most {$schema['maximum']}";
            }
        }

        if (is_array($value) && $type === 'array') {
            $errors = [...$errors, ...$this->validateArray($value, $schema, $path)];
        }

        if (is_array($value) && $type === 'object') {
            $errors = [...$errors, ...$this->validateObject($value, $schema, $path)];
        }

        return $errors;
    }

    private function matchesType(mixed $value, string $type): bool
    {
        return match ($type) {
            'string' => is_string($value),
            'integer' => is_int($value),
            'number' => is_int($value) || is_float($value),
            'boolean' => is_bool($value),
            'array' => is_array($value) && array_is_list($value),
            'object' => is_array($value) && ($value === [] || ! array_is_list($value)),
            default => true,
        };
    }

    /**
     * @param  array<string, mixed>  $schema
     * @return list<string>
     */
    private function validateString(string $value, array $schema, string $path): array
    {
        $errors = [];

        if (isset($schema['minLength']) && mb_strlen($value) < (int) $schema['minLength']) {
            $errors[] = "$path must have at least {$schema['minLength']} characters";
        }
        if (isset($schema['maxLength']) && mb_strlen($value) > (int) $schema['maxLength']) {
            $errors[] = "$path must have at most {$schema['maxLength']} characters";
        }
        if (isset($schema['pattern']) && preg_match('/'.str_replace('/', '\/', (string) $schema['pattern']).'/u', $value) !== 1) {
            $errors[] = "$path has an invalid format";
        }

        $format = $schema['format'] ?? null;
        if ($format === 'date' && (preg_match('/^\d{4}-\d{2}-\d{2}$/', $value) !== 1 || strtotime($value) === false)) {
            $errors[] = "$path must be a date (YYYY-MM-DD)";
        }
        if ($format === 'uuid' && preg_match('/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i', $value) !== 1) {
            $errors[] = "$path must be a UUID";
        }

        return $errors;
    }

    /**
     * @param  array<int, mixed>  $value
     * @param  array<string, mixed>  $schema
     * @return list<string>
     */
    private function validateArray(array $value, array $schema, string $path): array
    {
        $errors = [];

        if (isset($schema['minItems']) && count($value) < (int) $schema['minItems']) {
            $errors[] = "$path must have at least {$schema['minItems']} items";
        }
        if (isset($schema['maxItems']) && count($value) > (int) $schema['maxItems']) {
            $errors[] = "$path must have at most {$schema['maxItems']} items";
        }
        if (isset($schema['items']) && is_array($schema['items'])) {
            foreach ($value as $index => $item) {
                $errors = [...$errors, ...$this->validate($item, $schema['items'], "{$path}[{$index}]")];
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $value
     * @param  array<string, mixed>  $schema
     * @return list<string>
     */
    private function validateObject(array $value, array $schema, string $path): array
    {
        $errors = [];
        $properties = is_array($schema['properties'] ?? null) ? $schema['properties'] : [];

        foreach ((array) ($schema['required'] ?? []) as $required) {
            if (! array_key_exists((string) $required, $value) || $value[(string) $required] === null) {
                $errors[] = "$path.$required is required";
            }
        }

        foreach ($value as $key => $item) {
            $key = (string) $key;

            if (! isset($properties[$key])) {
                if (($schema['additionalProperties'] ?? true) === false) {
                    $errors[] = "$path.$key is not allowed";
                }

                continue;
            }

            if ($item !== null) {
                $errors = [...$errors, ...$this->validate($item, $properties[$key], "$path.$key")];
            }
        }

        return $errors;
    }
}
