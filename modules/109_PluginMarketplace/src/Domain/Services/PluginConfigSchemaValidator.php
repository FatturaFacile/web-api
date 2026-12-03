<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

/**
 * JSON Schema subset of the plugin configuration form: a flat object whose properties are string, integer, number or boolean with `enum`, `minLength`,
 * `maxLength`, `pattern`, `format` (email, uri), `minimum`, `maximum`, `default` and the `x-secret` flag of write-only values. `title` and `description`
 * are plugin localization keys, never literal sentences. The same schema drives the server validation and the dynamic form of the web client.
 *
 * @phpstan-type Violation array{path: string, rule: string}
 */
final class PluginConfigSchemaValidator
{
    public const string MASK = '********';

    private const array TYPES = ['string', 'integer', 'number', 'boolean'];

    private const string PROPERTY_PATTERN = '/^[a-z][a-zA-Z0-9_]{0,40}$/';

    /**
     * Structural check of the schema declared by a manifest.
     *
     * @param  array<string, mixed>  $schema
     * @return list<array{path: string, rule: string}>
     */
    public function schemaErrors(array $schema): array
    {
        $errors = [];

        if (($schema['type'] ?? 'object') !== 'object') {
            $errors[] = ['path' => 'config_schema.type', 'rule' => 'schema_root_not_object'];
        }

        $properties = $schema['properties'] ?? null;

        if (! is_array($properties) || $properties === [] || array_is_list($properties)) {
            return [...$errors, ['path' => 'config_schema.properties', 'rule' => 'schema_properties_required']];
        }

        foreach ($properties as $name => $definition) {
            $path = 'config_schema.properties.'.$name;

            if (! is_string($name) || preg_match(self::PROPERTY_PATTERN, $name) !== 1) {
                $errors[] = ['path' => $path, 'rule' => 'schema_property_name'];

                continue;
            }

            if (! is_array($definition)) {
                $errors[] = ['path' => $path, 'rule' => 'schema_property_invalid'];

                continue;
            }

            $errors = [...$errors, ...$this->propertyErrors($path, $definition)];
        }

        foreach ((array) ($schema['required'] ?? []) as $required) {
            if (! is_string($required) || ! array_key_exists($required, $properties)) {
                $errors[] = ['path' => 'config_schema.required', 'rule' => 'schema_required_unknown'];
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $definition
     * @return list<array{path: string, rule: string}>
     */
    private function propertyErrors(string $path, array $definition): array
    {
        $errors = [];
        $type = $definition['type'] ?? null;

        if (! is_string($type) || ! in_array($type, self::TYPES, true)) {
            return [['path' => $path.'.type', 'rule' => 'schema_type_unsupported']];
        }

        foreach (['title', 'description'] as $label) {
            if (isset($definition[$label]) && (! is_string($definition[$label]) || preg_match('/^[a-z0-9_.]{1,80}$/', $definition[$label]) !== 1)) {
                $errors[] = ['path' => $path.'.'.$label, 'rule' => 'schema_label_not_key'];
            }
        }

        if (isset($definition['pattern'])) {
            $pattern = $definition['pattern'];

            if ($type !== 'string' || ! is_string($pattern) || strlen($pattern) > 200 || @preg_match($this->delimited($pattern), '') === false) {
                $errors[] = ['path' => $path.'.pattern', 'rule' => 'schema_pattern_invalid'];
            }
        }

        if (isset($definition['enum']) && (! is_array($definition['enum']) || $definition['enum'] === [] || array_filter($definition['enum'], static fn (mixed $v): bool => ! is_scalar($v)) !== [])) {
            $errors[] = ['path' => $path.'.enum', 'rule' => 'schema_enum_invalid'];
        }

        if (isset($definition['format']) && ($type !== 'string' || ! in_array($definition['format'], ['email', 'uri'], true))) {
            $errors[] = ['path' => $path.'.format', 'rule' => 'schema_format_unsupported'];
        }

        if (isset($definition['x-secret']) && ($definition['x-secret'] !== true || $type !== 'string')) {
            $errors[] = ['path' => $path.'.x-secret', 'rule' => 'schema_secret_invalid'];
        }

        if (array_key_exists('default', $definition) && ! $this->matchesType($type, $definition['default'])) {
            $errors[] = ['path' => $path.'.default', 'rule' => 'schema_default_type'];
        }

        return $errors;
    }

    /**
     * Validation of the values entered by the administrator.
     *
     * @param  array<string, mixed>  $schema
     * @param  array<string, mixed>  $values
     * @return list<array{path: string, rule: string}>
     */
    public function validate(array $schema, array $values): array
    {
        $errors = [];
        /** @var array<string, array<string, mixed>> $properties */
        $properties = (array) ($schema['properties'] ?? []);

        foreach (array_keys($values) as $name) {
            if (! array_key_exists((string) $name, $properties)) {
                $errors[] = ['path' => 'settings.'.$name, 'rule' => 'unknown_property'];
            }
        }

        foreach ((array) ($schema['required'] ?? []) as $required) {
            $value = $values[$required] ?? null;

            if ($value === null || $value === '') {
                $errors[] = ['path' => 'settings.'.$required, 'rule' => 'required'];
            }
        }

        foreach ($properties as $name => $definition) {
            $value = $values[$name] ?? null;

            if ($value === null || $value === '') {
                continue;
            }

            foreach ($this->valueRules($definition, $value) as $rule) {
                $errors[] = ['path' => 'settings.'.$name, 'rule' => $rule];
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $definition
     * @return list<string>
     */
    private function valueRules(array $definition, mixed $value): array
    {
        $type = (string) $definition['type'];

        if (! $this->matchesType($type, $value)) {
            return ['type'];
        }

        $rules = [];

        if (isset($definition['enum']) && ! in_array($value, (array) $definition['enum'], true)) {
            $rules[] = 'enum';
        }

        if ($type === 'string') {
            $text = (string) $value;
            $length = mb_strlen($text);

            if (isset($definition['minLength']) && $length < (int) $definition['minLength']) {
                $rules[] = 'min_length';
            }

            if (isset($definition['maxLength']) && $length > (int) $definition['maxLength']) {
                $rules[] = 'max_length';
            }

            if (isset($definition['pattern']) && preg_match($this->delimited((string) $definition['pattern']), $text) !== 1) {
                $rules[] = 'pattern';
            }

            if (($definition['format'] ?? null) === 'email' && filter_var($text, FILTER_VALIDATE_EMAIL) === false) {
                $rules[] = 'email';
            }

            if (($definition['format'] ?? null) === 'uri' && ! (filter_var($text, FILTER_VALIDATE_URL) !== false && str_starts_with($text, 'https://'))) {
                $rules[] = 'uri';
            }
        }

        if (($type === 'integer' || $type === 'number') && is_numeric($value)) {
            if (isset($definition['minimum']) && $value < $definition['minimum']) {
                $rules[] = 'minimum';
            }

            if (isset($definition['maximum']) && $value > $definition['maximum']) {
                $rules[] = 'maximum';
            }
        }

        return $rules;
    }

    /**
     * Values with the defaults of the schema applied to the missing properties.
     *
     * @param  array<string, mixed>  $schema
     * @param  array<string, mixed>  $values
     * @return array<string, mixed>
     */
    public function applyDefaults(array $schema, array $values): array
    {
        /** @var array<string, array<string, mixed>> $properties */
        $properties = (array) ($schema['properties'] ?? []);

        foreach ($properties as $name => $definition) {
            if (($values[$name] ?? null) === null && array_key_exists('default', $definition)) {
                $values[$name] = $definition['default'];
            }
        }

        return $values;
    }

    /**
     * @param  array<string, mixed>  $schema
     * @return list<string>
     */
    public function secretFields(array $schema): array
    {
        $secrets = [];

        foreach ((array) ($schema['properties'] ?? []) as $name => $definition) {
            if (is_array($definition) && ($definition['x-secret'] ?? false) === true) {
                $secrets[] = (string) $name;
            }
        }

        return $secrets;
    }

    /**
     * The values as the client may see them: a secret that has a value shows the mask, never the value.
     *
     * @param  array<string, mixed>  $schema
     * @param  array<string, mixed>  $values
     * @return array<string, mixed>
     */
    public function mask(array $schema, array $values): array
    {
        foreach ($this->secretFields($schema) as $name) {
            if (isset($values[$name]) && $values[$name] !== '') {
                $values[$name] = self::MASK;
            }
        }

        return $values;
    }

    /**
     * A secret sent back as the mask (or left out) keeps the stored value, so the client never needs to know it.
     *
     * @param  array<string, mixed>  $schema
     * @param  array<string, mixed>  $incoming
     * @param  array<string, mixed>  $stored
     * @return array<string, mixed>
     */
    public function mergeSecrets(array $schema, array $incoming, array $stored): array
    {
        foreach ($this->secretFields($schema) as $name) {
            if (($incoming[$name] ?? self::MASK) === self::MASK && isset($stored[$name])) {
                $incoming[$name] = $stored[$name];
            }
        }

        return $incoming;
    }

    private function matchesType(string $type, mixed $value): bool
    {
        return match ($type) {
            'string' => is_string($value),
            'integer' => is_int($value),
            'number' => is_int($value) || is_float($value),
            'boolean' => is_bool($value),
            default => false,
        };
    }

    private function delimited(string $pattern): string
    {
        return '~'.str_replace('~', '\~', $pattern).'~u';
    }
}
