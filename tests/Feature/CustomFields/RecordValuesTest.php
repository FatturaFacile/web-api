<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;

require_once __DIR__.'/CustomFieldsSupport.php';

uses(RefreshDatabase::class);

test('values are validated by the definitions on create and returned with their display values', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'account_manager', 'is_required' => true, 'config' => ['max_length' => 10]]);
    cfDefine($this, ['key' => 'seats', 'type' => 'number', 'config' => ['min' => 1, 'max' => 100]]);
    cfDefine($this, ['key' => 'tier', 'type' => 'select', 'config' => ['options' => [['value' => 'gold', 'label' => 'Gold plan'], ['value' => 'silver', 'label' => 'Silver plan']]]]);

    cfCreateContact($this)->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.account_manager']);
    cfCreateContact($this, ['custom_fields' => ['account_manager' => 'much too long value']])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.account_manager']);
    cfCreateContact($this, ['custom_fields' => ['account_manager' => 'Anna', 'seats' => 0]])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.seats']);
    cfCreateContact($this, ['custom_fields' => ['account_manager' => 'Anna', 'seats' => 'many']])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.seats']);
    cfCreateContact($this, ['custom_fields' => ['account_manager' => 'Anna', 'tier' => 'bronze']])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.tier']);

    $created = cfCreateContact($this, ['custom_fields' => ['account_manager' => 'Anna', 'seats' => '12', 'tier' => 'gold']])
        ->assertCreated()
        ->assertJsonPath('data.custom_fields.account_manager', 'Anna')
        ->assertJsonPath('data.custom_fields.seats', 12)
        ->assertJsonPath('data.custom_fields.tier', 'gold')
        ->assertJsonPath('data.custom_fields_display.tier', 'Gold plan')
        ->json('data');

    $this->getJson(CF_CONTACTS.'/'.$created['id'])->assertOk()->assertJsonPath('data.custom_fields.tier', 'gold');
});

test('a key that has no definition is refused instead of being stored', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'known_field']);

    cfCreateContact($this, ['custom_fields' => ['known_field' => 'x', 'unknown_field' => 'y']])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.unknown_field']);
});

test('multiselect and boolean and date fields are normalised', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'channels', 'type' => 'multiselect', 'config' => ['options' => [['value' => 'mail'], ['value' => 'tel'], ['value' => 'sms']]]]);
    cfDefine($this, ['key' => 'vip', 'type' => 'boolean']);
    cfDefine($this, ['key' => 'renewal', 'type' => 'date']);

    cfCreateContact($this, ['custom_fields' => ['channels' => ['mail', 'bogus']]])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.channels.1']);
    cfCreateContact($this, ['custom_fields' => ['renewal' => 'not a date']])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.renewal']);

    cfCreateContact($this, ['custom_fields' => ['channels' => ['mail', 'sms'], 'vip' => true, 'renewal' => '2027-06-30']])
        ->assertCreated()
        ->assertJsonPath('data.custom_fields.channels', ['mail', 'sms'])
        ->assertJsonPath('data.custom_fields.vip', true)
        ->assertJsonPath('data.custom_fields.renewal', '2027-06-30');
});

test('a field required only under a condition is enforced only when the condition holds', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'swiss_uid', 'required_rule' => ['combinator' => 'and', 'conditions' => [['field' => 'country', 'operator' => 'eq', 'value' => 'CH']]]]);

    cfCreateContact($this, ['country' => 'IT'])->assertCreated();
    cfCreateContact($this, ['country' => 'CH'])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.swiss_uid']);
    cfCreateContact($this, ['country' => 'CH', 'custom_fields' => ['swiss_uid' => 'CHE-123.456.789']])->assertCreated();
});

test('a required field that is hidden by its visibility rule is not demanded', function (): void {
    cfSetUp($this);
    cfDefine($this, [
        'key' => 'ch_only_note',
        'is_required' => true,
        'visibility_rule' => ['combinator' => 'and', 'conditions' => [['field' => 'country', 'operator' => 'eq', 'value' => 'CH']]],
    ]);

    cfCreateContact($this, ['country' => 'IT'])->assertCreated();
    cfCreateContact($this, ['country' => 'CH'])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.ch_only_note']);
});

test('formula fields are computed on save, can read each other and ignore what the client sends', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'seats', 'type' => 'number']);
    cfDefine($this, ['key' => 'price', 'type' => 'number', 'config' => ['precision' => 2]]);
    cfDefine($this, ['key' => 'total', 'type' => 'formula', 'config' => ['expression' => 'round(custom.seats * custom.price, 2)', 'precision' => 2]]);
    cfDefine($this, ['key' => 'total_with_vat', 'type' => 'formula', 'config' => ['expression' => 'round(custom.total * 1.081, 2)', 'precision' => 2]]);

    $created = cfCreateContact($this, ['custom_fields' => ['seats' => 3, 'price' => 19.9, 'total' => 999999]])
        ->assertCreated()
        ->assertJsonPath('data.custom_fields.total', 59.7)
        ->assertJsonPath('data.custom_fields.total_with_vat', 64.54)
        ->json('data');

    $this->putJson(CF_API.'/records/customer/'.$created['id'], ['custom_fields' => ['seats' => 10]])
        ->assertOk()
        ->assertJsonPath('data.custom_fields.total', 199)
        ->assertJsonPath('data.custom_fields.total_with_vat', 215.1);
});

test('a default value fills a new record only', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'tier', 'type' => 'select', 'default_value' => 'silver', 'config' => ['options' => [['value' => 'gold'], ['value' => 'silver']]]]);

    $created = cfCreateContact($this)->assertCreated()->assertJsonPath('data.custom_fields.tier', 'silver')->json('data');

    $this->putJson(CF_API.'/records/customer/'.$created['id'], ['custom_fields' => ['tier' => 'gold']])->assertOk()->assertJsonPath('data.custom_fields.tier', 'gold');
});

test('an update merges the given values into the stored ones and an empty value clears a field', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'alpha']);
    cfDefine($this, ['key' => 'beta']);

    $id = cfCreateContact($this, ['custom_fields' => ['alpha' => 'A', 'beta' => 'B']])->assertCreated()->json('data.id');

    $this->putJson(CF_API.'/records/customer/'.$id, ['custom_fields' => ['alpha' => 'A2']])->assertOk()
        ->assertJsonPath('data.custom_fields.alpha', 'A2')
        ->assertJsonPath('data.custom_fields.beta', 'B');

    $response = $this->putJson(CF_API.'/records/customer/'.$id, ['custom_fields' => ['beta' => null]])->assertOk();

    expect($response->json('data.custom_fields'))->toHaveKey('alpha')->not->toHaveKey('beta');
});

test('an entity reference must point to a record of the same company', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'parent_account', 'type' => 'entity_reference', 'config' => ['target_entity' => 'customer']]);

    $parent = cfCreateContact($this, ['company_name' => 'Parent Holding'])->assertCreated()->json('data.id');

    cfCreateContact($this, ['custom_fields' => ['parent_account' => (string) Str::uuid()]])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.parent_account']);
    cfCreateContact($this, ['custom_fields' => ['parent_account' => 'not-a-uuid']])->assertUnprocessable();

    $child = cfCreateContact($this, ['custom_fields' => ['parent_account' => $parent]])
        ->assertCreated()
        ->assertJsonPath('data.custom_fields.parent_account', $parent)
        ->assertJsonPath('data.custom_fields_display.parent_account', 'Parent Holding')
        ->json('data');

    // Another company can not point to it.
    treasuryActor($this, 'admin', $this->otherTenant);
    cfDefine($this, ['key' => 'parent_account', 'type' => 'entity_reference', 'config' => ['target_entity' => 'customer']]);
    cfCreateContact($this, ['custom_fields' => ['parent_account' => $child['id']]])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.parent_account']);
});

test('the reference lookup finds records by text inside the company only', function (): void {
    cfSetUp($this);
    cfCreateContact($this, ['company_name' => 'Zeta Logistics'])->assertCreated();

    $this->getJson(CF_API.'/references/customer?q=Zeta')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.label', 'Zeta Logistics');
    $this->getJson(CF_API.'/references/secrets?q=x')->assertNotFound();

    treasuryActor($this, 'admin', $this->otherTenant);
    $this->getJson(CF_API.'/references/customer?q=Zeta')->assertOk()->assertJsonCount(0, 'data');
});

test('the definitions of another company never apply to my records', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'only_mine', 'is_required' => true]);

    treasuryActor($this, 'admin', $this->otherTenant);

    cfCreateContact($this)->assertCreated();
    cfCreateContact($this, ['custom_fields' => ['only_mine' => 'x']])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.only_mine']);
});

test('the list is filtered and sorted by custom fields and unknown or hostile keys are ignored', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'score', 'type' => 'number']);
    cfDefine($this, ['key' => 'tier', 'type' => 'select', 'config' => ['options' => [['value' => 'gold'], ['value' => 'silver']]]]);
    cfDefine($this, ['key' => 'region']);

    cfCreateContact($this, ['company_name' => 'Low', 'custom_fields' => ['score' => 2, 'tier' => 'silver', 'region' => 'North']])->assertCreated();
    cfCreateContact($this, ['company_name' => 'Mid', 'custom_fields' => ['score' => 10, 'tier' => 'gold', 'region' => 'South']])->assertCreated();
    cfCreateContact($this, ['company_name' => 'High', 'custom_fields' => ['score' => 100, 'tier' => 'gold']])->assertCreated();
    cfCreateContact($this, ['company_name' => 'None'])->assertCreated();

    $names = static fn ($response): array => collect(cfRows($response))->pluck('company_name')->all();

    expect($names($this->getJson(CF_CONTACTS.'?cf_filter[score]=gte:10')))->toEqualCanonicalizing(['Mid', 'High'])
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[score][lt]=10')))->toBe(['Low'])
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[tier]=gold')))->toEqualCanonicalizing(['Mid', 'High'])
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[tier]=in:gold,silver')))->toHaveCount(3)
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[region]=like:ou')))->toBe(['Mid'])
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[region]=empty:')))->toEqualCanonicalizing(['High', 'None'])
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[region]=not_empty:')))->toEqualCanonicalizing(['Low', 'Mid'])
        ->and($names($this->getJson(CF_CONTACTS.'?cf_filter[score]=gte:5&cf_filter[tier]=silver')))->toBe([]);

    // Numbers sort as numbers (100 after 10 after 2), not as text.
    $sorted = $names($this->getJson(CF_CONTACTS.'?cf_filter[score]=gt:0&cf_sort=score'));
    $descending = $names($this->getJson(CF_CONTACTS.'?cf_filter[score]=gt:0&cf_sort=-score'));

    expect($sorted)->toBe(['Low', 'Mid', 'High'])->and($descending)->toBe(['High', 'Mid', 'Low']);

    // A key with SQL in it, or one that is not defined, never reaches the query and never breaks it.
    $hostile = $this->getJson(CF_CONTACTS."?cf_filter[score') OR 1=1 --]=1&cf_filter[ghost]=x&cf_sort=score;DROP TABLE contacts");
    expect($hostile->status())->toBeLessThan(500);
    expect($names($this->getJson(CF_CONTACTS)))->toHaveCount(4);
});

test('the list is exported as csv with the custom field columns and formula cells are neutralised', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'note']);

    cfCreateContact($this, ['company_name' => 'Exported Srl', 'custom_fields' => ['note' => '=HYPERLINK("http://evil.test","x")']])->assertCreated();

    $response = $this->get(CF_API.'/export/customer?format=csv&columns[0]=company_name&columns[1]=cf.note', ['Accept' => 'text/csv'])->assertOk();
    $csv = $response->streamedContent();

    expect($csv)->toContain('Exported Srl')
        ->and($csv)->toContain('note')
        ->and($csv)->not->toContain(',=HYPERLINK')
        ->and($csv)->toContain("'=HYPERLINK");
});

test('the custom values of a record are read and written through the records endpoint with the same rules', function (): void {
    cfSetUp($this);
    cfDefine($this, ['key' => 'seats', 'type' => 'number', 'config' => ['min' => 1]]);
    $id = cfCreateContact($this)->assertCreated()->json('data.id');

    $this->putJson(CF_API.'/records/customer/'.$id, ['custom_fields' => ['seats' => 0]])->assertUnprocessable()->assertJsonValidationErrors(['custom_fields.seats']);
    $this->putJson(CF_API.'/records/customer/'.$id, ['custom_fields' => ['seats' => 5]])->assertOk()->assertJsonPath('data.custom_fields.seats', 5);
    $this->getJson(CF_API.'/records/customer/'.$id)->assertOk()->assertJsonPath('data.custom_fields.seats', 5);

    treasuryActor($this, 'admin', $this->otherTenant);
    $this->getJson(CF_API.'/records/customer/'.$id)->assertNotFound();
});
