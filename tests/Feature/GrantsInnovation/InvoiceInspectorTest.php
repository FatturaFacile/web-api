<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/GrantsSupport.php';

uses(RefreshDatabase::class);

test('an invoice with the CUP and the clause of the project is compliant', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml()])
        ->assertCreated()
        ->assertJsonPath('data.compliance_status', 'compliant')
        ->assertJsonPath('data.cup_found', true)
        ->assertJsonPath('data.clause_found', true)
        ->assertJsonPath('data.invoice_number', 'FT-2027/1')
        ->assertJsonPath('data.supplier_name', 'Acme Macchine Srl')
        ->assertJsonPath('data.expected_cup_code', GR_TEST_CUP)
        ->json('data');

    expect($check['resolved_at'])->not->toBeNull()
        ->and($check['xml_snippet'])->toContain('CodiceCUP')
        ->and(collect($check['xml_matched_fields'])->firstWhere('field', 'DatiOrdineAcquisto/CodiceCUP'))->toMatchArray(['value' => GR_TEST_CUP, 'matched' => true]);
});

test('a missing CUP, a missing clause and both are told apart with the XML fields found', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $noCup = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['cup' => null, 'number' => 'A'])])->json('data');
    $noClause = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['causale' => 'Fornitura', 'number' => 'B'])])->json('data');
    $neither = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['cup' => null, 'causale' => null, 'number' => 'C'])])->json('data');

    expect($noCup['compliance_status'])->toBe('missing_cup')->and($noCup['cup_found'])->toBeFalse()->and($noCup['clause_found'])->toBeTrue()
        ->and($noClause['compliance_status'])->toBe('missing_clause')->and($noClause['clause_found'])->toBeFalse()
        ->and($neither['compliance_status'])->toBe('missing_both')
        ->and($noClause['resolved_at'])->toBeNull();

    expect(collect($this->getJson(GR_API.'/invoice-checks?open_only=1')->json('data'))->pluck('invoice_number')->sort()->values()->all())->toBe(['A', 'B', 'C']);
    expect(collect($this->getJson(GR_API.'/invoice-checks?compliance_status=missing_cup')->json('data'))->pluck('invoice_number')->all())->toBe(['A']);
});

test('the clause is accepted in reordered and abbreviated wording', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['causale' => 'Acquisto ex D.L. n. 19/2024, art. 38'])])->assertCreated()->json('data');

    expect($check['compliance_status'])->toBe('compliant');
});

test('scanning the same inbound invoice again replaces the previous result', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $inbound = (string) Str::uuid();

    $first = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'inbound_invoice_id' => $inbound, 'xml' => grInvoiceXml(['cup' => null])])->json('data');
    $second = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'inbound_invoice_id' => $inbound, 'xml' => grInvoiceXml()])->json('data');

    expect($second['id'])->toBe($first['id'])->and($second['compliance_status'])->toBe('compliant')->and(DB::table('grants_invoice_compliance_checks')->count())->toBe(1);
});

test('a regularised invoice stays regularised when its original XML is scanned again', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $inbound = (string) Str::uuid();
    $xml = grInvoiceXml(['cup' => null]);

    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'inbound_invoice_id' => $inbound, 'xml' => $xml])->json('data');
    $this->postJson(GR_API.'/invoice-checks/'.$check['id'].'/regularization', ['document_type' => 'supplier_integration'])->assertOk();
    $this->postJson(GR_API.'/invoice-checks/'.$check['id'].'/regularization/complete', [])->assertOk();

    $again = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'inbound_invoice_id' => $inbound, 'xml' => $xml])->json('data');

    expect($again['compliance_status'])->toBe('regularized');
});

test('the regularisation workflow gives the draft with the values to put on the corrective document and then closes the anomaly', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['cup' => null, 'causale' => 'Fornitura'])])->json('data');
    $path = GR_API.'/invoice-checks/'.$check['id'];

    $this->postJson($path.'/regularization/complete', [])->assertUnprocessable()->assertJsonPath('code', 'regularization_draft_required');

    $draft = $this->postJson($path.'/regularization', ['document_type' => 'TD20', 'notes' => 'Send before the 15th'])->assertOk()->json('data');

    expect($draft['regularization_document_type'])->toBe('TD20')
        ->and($draft['regularization_notes'])->toBe('Send before the 15th')
        ->and($draft['regularization_draft']['steps'])->toContain('prepare_td20', 'send_to_sdi')
        ->and($draft['regularization_draft']['draft'])->toBe(['cup' => GR_TEST_CUP, 'causale' => GR_TEST_CLAUSE])
        ->and($draft['compliance_status'])->toBe('missing_both');

    $done = $this->postJson($path.'/regularization/complete', ['notes' => 'TD20 n. 3 sent'])->assertOk()->json('data');

    expect($done['compliance_status'])->toBe('regularized')->and($done['resolved_at'])->not->toBeNull()->and($done['regularization_notes'])->toBe('TD20 n. 3 sent');

    $this->postJson($path.'/regularization', ['document_type' => 'TD20'])->assertUnprocessable()->assertJsonPath('code', 'regularization_not_needed');
    $this->postJson($path.'/regularization/complete', [])->assertUnprocessable()->assertJsonPath('code', 'regularization_not_needed');
});

test('an unknown regularisation document or an unreadable XML is refused', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['cup' => null])])->json('data');

    $this->postJson(GR_API.'/invoice-checks/'.$check['id'].'/regularization', ['document_type' => 'TD99'])->assertUnprocessable()->assertJsonValidationErrors(['document_type']);
    $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => '<broken'])->assertUnprocessable()->assertJsonPath('code', 'invoice_xml_invalid');
    $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id']])->assertUnprocessable()->assertJsonValidationErrors(['xml']);
    $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => (string) Str::uuid(), 'xml' => grInvoiceXml()])->assertNotFound()->assertJsonPath('code', 'project_not_found');
});

test('the checks of another company are not visible', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['cup' => null])])->json('data');

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(GR_API.'/invoice-checks/'.$check['id'])->assertNotFound()->assertJsonPath('code', 'check_not_found');
    expect($this->getJson(GR_API.'/invoice-checks')->json('data'))->toBe([]);
});
