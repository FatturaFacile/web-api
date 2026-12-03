<?php

declare(strict_types=1);

use Modules\PluginMarketplace\Domain\Services\PluginConfigSchemaValidator;

/**
 * @return array<string, mixed>
 */
function plgSchema(): array
{
    return [
        'type' => 'object',
        'required' => ['account', 'secret'],
        'properties' => [
            'account' => ['type' => 'string', 'title' => 'field_account', 'pattern' => '^[0-9]{4}$'],
            'secret' => ['type' => 'string', 'title' => 'field_secret', 'minLength' => 8, 'maxLength' => 20, 'x-secret' => true],
            'mode' => ['type' => 'string', 'enum' => ['live', 'test'], 'default' => 'test'],
            'retries' => ['type' => 'integer', 'minimum' => 1, 'maximum' => 5, 'default' => 3],
            'ratio' => ['type' => 'number', 'minimum' => 0, 'maximum' => 1],
            'notify' => ['type' => 'boolean', 'default' => true],
            'mail' => ['type' => 'string', 'format' => 'email'],
            'endpoint' => ['type' => 'string', 'format' => 'uri'],
        ],
    ];
}

/**
 * @param  array<string, mixed>  $values
 * @return list<string>
 */
function plgValueRules(array $values): array
{
    return array_map(static fn (array $error): string => $error['path'].':'.$error['rule'], (new PluginConfigSchemaValidator)->validate(plgSchema(), $values));
}

test('a well formed schema has no errors', function (): void {
    expect((new PluginConfigSchemaValidator)->schemaErrors(plgSchema()))->toBe([]);
});

test('schema mistakes are reported with their path', function (): void {
    $validator = new PluginConfigSchemaValidator;
    $rules = static fn (array $schema): array => array_column($validator->schemaErrors($schema), 'rule');

    expect($rules(['type' => 'array', 'properties' => ['a' => ['type' => 'string']]]))->toContain('schema_root_not_object')
        ->and($rules(['type' => 'object', 'properties' => []]))->toContain('schema_properties_required')
        ->and($rules(['properties' => ['Bad-Name' => ['type' => 'string']]]))->toContain('schema_property_name')
        ->and($rules(['properties' => ['a' => ['type' => 'object']]]))->toContain('schema_type_unsupported')
        ->and($rules(['properties' => ['a' => ['type' => 'string', 'title' => 'A literal sentence']]]))->toContain('schema_label_not_key')
        ->and($rules(['properties' => ['a' => ['type' => 'string', 'pattern' => '(unclosed']]]))->toContain('schema_pattern_invalid')
        ->and($rules(['properties' => ['a' => ['type' => 'string', 'enum' => []]]]))->toContain('schema_enum_invalid')
        ->and($rules(['properties' => ['a' => ['type' => 'string', 'format' => 'date']]]))->toContain('schema_format_unsupported')
        ->and($rules(['properties' => ['a' => ['type' => 'integer', 'x-secret' => true]]]))->toContain('schema_secret_invalid')
        ->and($rules(['properties' => ['a' => ['type' => 'integer', 'default' => 'x']]]))->toContain('schema_default_type')
        ->and($rules(['properties' => ['a' => ['type' => 'string']], 'required' => ['b']]))->toContain('schema_required_unknown');
});

test('valid values pass', function (): void {
    expect(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'mode' => 'live', 'retries' => 2, 'ratio' => 0.5, 'notify' => false, 'mail' => 'a@b.ch', 'endpoint' => 'https://api.example.com/v1']))->toBe([]);
});

test('required, type, enum and range rules are enforced', function (): void {
    expect(plgValueRules([]))->toBe(['settings.account:required', 'settings.secret:required'])
        ->and(plgValueRules(['account' => '12', 'secret' => 'abcdefgh']))->toBe(['settings.account:pattern'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'short']))->toBe(['settings.secret:min_length'])
        ->and(plgValueRules(['account' => '1234', 'secret' => str_repeat('x', 21)]))->toBe(['settings.secret:max_length'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'mode' => 'prod']))->toBe(['settings.mode:enum'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'retries' => 9]))->toBe(['settings.retries:maximum'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'retries' => '3']))->toBe(['settings.retries:type'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'ratio' => -1]))->toBe(['settings.ratio:minimum'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'notify' => 'yes']))->toBe(['settings.notify:type'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'mail' => 'nope']))->toBe(['settings.mail:email'])
        ->and(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'endpoint' => 'http://insecure.example.com']))->toBe(['settings.endpoint:uri']);
});

test('unknown properties are refused', function (): void {
    expect(plgValueRules(['account' => '1234', 'secret' => 'abcdefgh', 'extra' => 1]))->toBe(['settings.extra:unknown_property']);
});

test('defaults complete the missing values', function (): void {
    $values = (new PluginConfigSchemaValidator)->applyDefaults(plgSchema(), ['account' => '1234', 'secret' => 'abcdefgh', 'retries' => 5]);

    expect($values)->toMatchArray(['mode' => 'test', 'retries' => 5, 'notify' => true]);
});

test('secrets are masked for the client and survive a round trip of the mask', function (): void {
    $validator = new PluginConfigSchemaValidator;
    $stored = ['account' => '1234', 'secret' => 'the-real-secret'];

    $masked = $validator->mask(plgSchema(), $stored);
    expect($masked['secret'])->toBe(PluginConfigSchemaValidator::MASK)->and($masked['account'])->toBe('1234')
        ->and($validator->secretFields(plgSchema()))->toBe(['secret']);

    $kept = $validator->mergeSecrets(plgSchema(), $masked, $stored);
    expect($kept['secret'])->toBe('the-real-secret');

    $replaced = $validator->mergeSecrets(plgSchema(), ['account' => '1234', 'secret' => 'a-new-secret'], $stored);
    expect($replaced['secret'])->toBe('a-new-secret');
});
