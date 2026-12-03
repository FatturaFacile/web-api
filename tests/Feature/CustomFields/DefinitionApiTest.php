<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/CustomFieldsSupport.php';

uses(RefreshDatabase::class);

test('an administrator creates, lists, updates and shows a custom field and the answers use the seeded texts', function (): void {
    cfSetUp($this);

    $created = $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['config' => ['max_length' => 40]]))
        ->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('message', 'Custom field saved.')
        ->assertJsonPath('data.key', 'account_manager')
        ->assertJsonPath('data.type', 'text')
        ->assertJsonPath('data.is_active', true)
        ->json('data');

    $this->getJson(CF_API.'/definitions?entity_type=customer')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $created['id']);
    $this->getJson(CF_API.'/definitions?entity_type=product')->assertOk()->assertJsonCount(0, 'data');

    $this->putJson(CF_API.'/definitions/'.$created['id'], ['label' => 'Key account', 'is_required' => true])
        ->assertOk()
        ->assertJsonPath('data.label', 'Key account')
        ->assertJsonPath('data.is_required', true);

    $this->getJson(CF_API.'/definitions/'.$created['id'])->assertOk()->assertJsonPath('data.key', 'account_manager');
});

test('the eight field types are accepted with their configuration', function (): void {
    cfSetUp($this);

    cfDefine($this, ['key' => 'notes', 'type' => 'text']);
    cfDefine($this, ['key' => 'seats', 'type' => 'number', 'config' => ['min' => 0, 'max' => 500, 'precision' => 0]]);
    cfDefine($this, ['key' => 'renewal', 'type' => 'date']);
    cfDefine($this, ['key' => 'vip', 'type' => 'boolean']);
    cfDefine($this, ['key' => 'tier', 'type' => 'select', 'config' => ['options' => [['value' => 'gold', 'label' => 'Gold'], ['value' => 'silver', 'label' => 'Silver']]]]);
    cfDefine($this, ['key' => 'channels', 'type' => 'multiselect', 'config' => ['options' => [['value' => 'mail', 'label' => 'Mail'], ['value' => 'tel', 'label' => 'Phone']]]]);
    cfDefine($this, ['key' => 'double_seats', 'type' => 'formula', 'config' => ['expression' => 'custom.seats * 2', 'precision' => 0]]);
    cfDefine($this, ['key' => 'owner', 'type' => 'entity_reference', 'config' => ['target_entity' => 'user']]);

    $this->getJson(CF_API.'/definitions?entity_type=customer')->assertOk()->assertJsonCount(8, 'data');
});

test('the key has a safe shape and is unique for the entity of the company', function (): void {
    cfSetUp($this);
    cfDefine($this);

    $this->postJson(CF_API.'/definitions', cfDefinitionPayload())->assertUnprocessable()->assertJsonValidationErrors(['key']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'Bad Key!']))->assertUnprocessable()->assertJsonValidationErrors(['key']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => "x'; DROP TABLE contacts; --"]))->assertUnprocessable()->assertJsonValidationErrors(['key']);
    // The same key on another entity is fine.
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['entity_type' => 'product']))->assertCreated();
});

test('select fields need valid, distinct options', function (): void {
    cfSetUp($this);

    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'tier', 'type' => 'select']))->assertUnprocessable()->assertJsonValidationErrors(['config.options']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'tier', 'type' => 'select', 'config' => ['options' => [['value' => 'a'], ['value' => 'a']]]]))
        ->assertUnprocessable()
        ->assertJsonValidationErrors(['config.options']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'tier', 'type' => 'select', 'config' => ['options' => [['value' => ''], ['value' => 'b']]]]))
        ->assertUnprocessable();
});

test('number bounds, text patterns and reference targets are checked', function (): void {
    cfSetUp($this);

    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'n1', 'type' => 'number', 'config' => ['min' => 10, 'max' => 1]]))->assertUnprocessable()->assertJsonValidationErrors(['config.max']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'n2', 'type' => 'number', 'config' => ['precision' => 9]]))->assertUnprocessable()->assertJsonValidationErrors(['config.precision']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 't1', 'config' => ['pattern' => '([a-z']]))->assertUnprocessable()->assertJsonValidationErrors(['config.pattern']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'r1', 'type' => 'entity_reference', 'config' => ['target_entity' => 'secrets']]))->assertUnprocessable()->assertJsonValidationErrors(['config.target_entity']);
});

test('a formula must parse, read known fields and never loop', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'seats', 'type' => 'number']);

    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'bad', 'type' => 'formula', 'config' => ['expression' => 'custom.seats *']]))->assertUnprocessable()->assertJsonValidationErrors(['config.expression']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'bad', 'type' => 'formula', 'config' => ['expression' => 'system("id")']]))->assertUnprocessable()->assertJsonValidationErrors(['config.expression']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'bad', 'type' => 'formula', 'config' => ['expression' => 'custom.missing + 1']]))->assertUnprocessable()->assertJsonValidationErrors(['config.expression']);
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'self', 'type' => 'formula', 'config' => ['expression' => 'custom.self + 1']]))->assertUnprocessable()->assertJsonValidationErrors(['config.expression']);

    $first = cfDefine($this, ['key' => 'a', 'type' => 'formula', 'config' => ['expression' => 'custom.seats + 1']]);
    cfDefine($this, ['key' => 'b', 'type' => 'formula', 'config' => ['expression' => 'custom.a + 1']]);
    // Closing the circle (a reads b, b reads a) is refused.
    $this->putJson(CF_API.'/definitions/'.$first['id'], ['label' => 'A', 'config' => ['expression' => 'custom.b + 1']])->assertUnprocessable()->assertJsonValidationErrors(['config.expression']);
});

test('conditional rules are checked against the fields they read', function (): void {
    cfSetUp($this);

    $valid = ['combinator' => 'and', 'conditions' => [['field' => 'country', 'operator' => 'eq', 'value' => 'CH']]];
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'uid', 'visibility_rule' => $valid, 'required_rule' => $valid]))->assertCreated();

    $unknownField = ['combinator' => 'and', 'conditions' => [['field' => 'nonexistent', 'operator' => 'eq', 'value' => 1]]];
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'uid2', 'visibility_rule' => $unknownField]))->assertUnprocessable()->assertJsonValidationErrors(['visibility_rule']);

    $badOperator = ['combinator' => 'and', 'conditions' => [['field' => 'country', 'operator' => 'regex', 'value' => '.*']]];
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'uid3', 'required_rule' => $badOperator]))->assertUnprocessable()->assertJsonValidationErrors(['required_rule']);
});

test('archiving hides a field but keeps its values and restoring brings it back', function (): void {
    cfSetUp($this);
    $definition = cfDefine($this, ['key' => 'segment']);
    $contactId = cfCreateContact($this, ['custom_fields' => ['segment' => 'enterprise']])->assertCreated()->json('data.id');

    $this->deleteJson(CF_API.'/definitions/'.$definition['id'])->assertOk();
    $this->getJson(CF_API.'/definitions?entity_type=customer')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(CF_API.'/definitions?entity_type=customer&with_archived=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.archived_at', fn ($value): bool => $value !== null);

    // The value is still stored on the record.
    expect(DB::table('contacts')->where('id', $contactId)->value('custom_fields'))->toContain('enterprise');

    $this->postJson(CF_API.'/definitions/'.$definition['id'].'/restore')->assertOk();
    $this->getJson(CF_API.'/definitions?entity_type=customer')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CF_API.'/records/customer/'.$contactId)->assertOk()->assertJsonPath('data.custom_fields.segment', 'enterprise');
});

test('a new definition is effective on the next request without any other step', function (): void {
    cfSetUp($this);

    cfCreateContact($this)->assertCreated();
    cfDefine($this, ['key' => 'priority_code', 'is_required' => true]);

    cfCreateContact($this)->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.priority_code']);
});

test('the form of an entity answers the active fields with a default layout', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'first_field']);
    cfDefine($this, ['key' => 'second_field', 'tab_key' => 'finance', 'position' => 2]);

    $form = $this->getJson(CF_API.'/forms/customer')->assertOk()->json('data');

    expect(collect($form['fields'])->pluck('key')->all())->toEqualCanonicalizing(['first_field', 'second_field'])
        ->and($form['layout']['tabs'])->not->toBeEmpty();
});

test('the layout of a form is saved with tabs and sections and refuses unknown fields', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'alpha']);
    cfDefine($this, ['key' => 'beta']);

    $layout = ['tabs' => [
        ['key' => 'main', 'label' => 'Main', 'sections' => [['key' => 'basics', 'label' => 'Basics', 'collapsible' => true, 'collapsed' => false, 'columns' => 2, 'fields' => ['alpha']]]],
        ['key' => 'extra', 'label' => 'Extra', 'sections' => [['key' => 'more', 'label' => 'More', 'fields' => ['beta']]]],
    ]];

    $this->putJson(CF_API.'/layouts/customer', ['layout' => $layout])->assertOk()->assertJsonPath('data.layout.tabs.1.key', 'extra');
    $this->getJson(CF_API.'/layouts/customer')->assertOk()->assertJsonPath('data.layout.tabs.0.sections.0.fields.0', 'alpha');

    $unknown = ['tabs' => [['key' => 'main', 'label' => 'Main', 'sections' => [['key' => 'basics', 'fields' => ['alpha', 'ghost']]]]]];
    $this->putJson(CF_API.'/layouts/customer', ['layout' => $unknown])->assertUnprocessable();

    $duplicateTabs = ['tabs' => [
        ['key' => 'main', 'label' => 'One', 'sections' => []],
        ['key' => 'main', 'label' => 'Two', 'sections' => []],
    ]];
    $this->putJson(CF_API.'/layouts/customer', ['layout' => $duplicateTabs])->assertUnprocessable();
});

test('fields are reordered and moved between tabs and sections in one call', function (): void {
    cfSetUp($this);
    $first = cfDefine($this, ['key' => 'one', 'position' => 0]);
    $second = cfDefine($this, ['key' => 'two', 'position' => 1]);

    $this->postJson(CF_API.'/definitions/reorder', ['entity_type' => 'customer', 'items' => [
        ['id' => $second['id'], 'position' => 0, 'tab_key' => 'main', 'section_key' => 'top'],
        ['id' => $first['id'], 'position' => 1, 'tab_key' => 'main', 'section_key' => 'top'],
    ]])->assertOk();

    $keys = collect($this->getJson(CF_API.'/definitions?entity_type=customer')->assertOk()->json('data'))->sortBy('position')->pluck('key')->values()->all();

    expect($keys)->toBe(['two', 'one']);
});

test('definitions of a company are invisible and untouchable for another company', function (): void {
    cfSetUp($this);
    $definition = cfDefine($this, ['key' => 'secret_field']);

    $other = treasuryActor($this, 'admin', $this->otherTenant);

    $this->getJson(CF_API.'/definitions')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(CF_API.'/definitions/'.$definition['id'])->assertNotFound();
    $this->putJson(CF_API.'/definitions/'.$definition['id'], ['label' => 'Hijacked'])->assertNotFound();
    $this->deleteJson(CF_API.'/definitions/'.$definition['id'])->assertNotFound();

    // The same key is free in the other company.
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'secret_field']))->assertCreated();
    expect($other)->not->toBeNull()
        ->and(cfDefinitionCount($this->tenant->id))->toBe(1)
        ->and(cfDefinitionCount($this->otherTenant->id))->toBe(1);
});

test('only owners and administrators can write definitions while members can read them', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'visible_field']);

    treasuryActor($this, 'member');

    $this->getJson(CF_API.'/definitions')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson(CF_API.'/definitions', cfDefinitionPayload(['key' => 'forbidden_field']))->assertForbidden();
    $this->putJson(CF_API.'/layouts/customer', ['layout' => ['tabs' => [['key' => 'main', 'label' => 'Main', 'sections' => []]]]])->assertForbidden();
});

test('a formula can be evaluated for a preview without being saved', function (): void {
    cfSetUp($this);

    $this->postJson(CF_API.'/formula/evaluate', ['entity_type' => 'customer', 'expression' => 'round(custom.price * 1.081, 2)', 'context' => ['custom' => ['price' => 100]]])
        ->assertOk()
        ->assertJsonPath('data.result', 108.1)
        ->assertJsonPath('data.variables.0', 'custom.price');

    $this->postJson(CF_API.'/formula/evaluate', ['entity_type' => 'customer', 'expression' => 'exec("id")', 'context' => []])->assertUnprocessable();
});

test('the dictionary serves the texts of the module in the language of the user', function (): void {
    cfSetUp($this);

    $dictionary = $this->getJson(CF_API.'/dictionary')->assertOk()->json('data');

    expect($dictionary)->toHaveKeys(['texts', 'catalogs'])
        ->and(json_encode($dictionary))->toContain('Custom field saved.');
});
