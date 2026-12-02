<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\Mail\SupplierPortalAccessMail;
use Modules\SupplierPortal\Mail\SupplierPortalLoginMail;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\SupplierPortalUser;

require_once __DIR__.'/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

const SQ_SELF = '/api/v1/supplier-self-service';

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-10 09:00:00');
    $this->tenant = sqTenant();
    $this->buyer = sqMember($this->tenant, 'purchasing');
    $this->accountant = sqMember($this->tenant, 'accountant');
    $this->supplier = sqSupplier($this->tenant);
    $this->owner = sqPortalUser($this->tenant, $this->supplier, 'OWNER');
    $this->ownerToken = sqLoginToken($this->owner->email);
});

afterEach(fn () => app(TenantContext::class)->clear());

function sqLoginToken(string $email): string
{
    test()->flushHeaders();
    test()->postJson(SQ_SELF.'/auth/login-request', ['email' => $email])->assertOk();
    $code = Mail::sent(SupplierPortalLoginMail::class, static fn (SupplierPortalLoginMail $mail): bool => $mail->hasTo($email))->last()->code;
    test()->flushHeaders();

    return (string) test()->postJson(SQ_SELF.'/auth/verify', ['email' => $email, 'code' => $code])->assertOk()->json('data.token');
}

test('inviting a supplier creates the onboarding, an owner portal user and mails the legacy link and the one-time login', function (): void {
    $supplier = sqSupplier($this->tenant);

    $response = sqAct($this->buyer, $this->tenant)->postJson('/api/v1/supplier-portal/onboardings', ['supplier_id' => $supplier->id, 'country' => 'IT', 'invitation_email' => 'Referente@Fornitore.example'])->assertCreated();

    $user = SupplierPortalUser::query()->withoutGlobalScopes()->where('supplier_id', $supplier->id)->sole();
    expect($user->email)->toBe('referente@fornitore.example')->and($user->org_role)->toBe('OWNER')->and($user->status)->toBe('INVITED')->and($user->invited_by_user_id)->toBe((string) $this->buyer->id);

    Mail::assertSent(SupplierPortalAccessMail::class, fn (SupplierPortalAccessMail $mail): bool => $mail->hasTo('Referente@Fornitore.example'));
    $login = Mail::sent(SupplierPortalLoginMail::class, fn (SupplierPortalLoginMail $mail): bool => $mail->hasTo('referente@fornitore.example'))->sole();
    expect($login->kind)->toBe('invitation')->and($login->code)->toMatch('/^\d{6}$/')->and($login->link)->toContain('?token=');

    test()->flushHeaders();
    $session = test()->postJson(SQ_SELF.'/auth/verify', ['email' => 'referente@fornitore.example', 'code' => $login->code])->assertOk()->json('data');
    expect($session['user']['status'])->toBe('ACTIVE')->and($session['user']['org_role'])->toBe('OWNER');

    // Sending the personal link again does not create a second user.
    sqAct($this->buyer, $this->tenant)->postJson('/api/v1/supplier-portal/onboardings/'.$response->json('data.id').'/portal-access')->assertOk();
    expect(SupplierPortalUser::query()->withoutGlobalScopes()->where('supplier_id', $supplier->id)->count())->toBe(1);
});

test('the purchasing staff invites, lists, suspends, reactivates and re-invites the users of a supplier', function (): void {
    $client = sqAct($this->buyer, $this->tenant);
    $body = ['name' => 'Marta Rossi', 'email' => 'Marta@Fornitore.example', 'org_role' => 'LOGISTICS', 'locale' => 'de'];

    $created = $client->postJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users", $body)->assertCreated()->json('data');
    expect($created['email'])->toBe('marta@fornitore.example')->and($created['status'])->toBe('INVITED')->and($created['org_role'])->toBe('LOGISTICS')->and($created['locale'])->toBe('de')
        ->and($created)->not->toHaveKey('two_factor_secret');
    $mail = Mail::sent(SupplierPortalLoginMail::class, fn (SupplierPortalLoginMail $mail): bool => $mail->hasTo('marta@fornitore.example'))->sole();
    expect($mail->kind)->toBe('invitation');

    $client->postJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users", $body)->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'portal_user_exists');
    $client->postJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users", [...$body, 'org_role' => 'CEO'])->assertUnprocessable()->assertJsonValidationErrors('org_role');
    $client->postJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users", ['name' => 'X'])->assertUnprocessable();

    expect(collect($client->getJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users")->assertOk()->json('data'))->pluck('email')->sort()->values()->all())->toBe(collect([$this->owner->email, 'marta@fornitore.example'])->sort()->values()->all());

    $client->postJson("/api/v1/supplier-portal/portal-users/{$created['id']}/resend-invitation")->assertOk()->assertJsonPath('sent', true);
    expect(Mail::sent(SupplierPortalLoginMail::class, fn (SupplierPortalLoginMail $mail): bool => $mail->hasTo('marta@fornitore.example')))->toHaveCount(2);
    $client->postJson("/api/v1/supplier-portal/portal-users/{$this->owner->id}/resend-invitation")->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'portal_user_not_invited');

    $client->postJson("/api/v1/supplier-portal/portal-users/{$created['id']}/suspend")->assertOk()->assertJsonPath('data.status', 'SUSPENDED');
    $client->postJson("/api/v1/supplier-portal/portal-users/{$created['id']}/suspend")->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'portal_user_already_suspended');
    $client->postJson("/api/v1/supplier-portal/portal-users/{$created['id']}/reactivate")->assertOk()->assertJsonPath('data.status', 'INVITED');
    $client->postJson("/api/v1/supplier-portal/portal-users/{$created['id']}/reactivate")->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'portal_user_not_suspended');

    // The back office may even suspend the only owner of a supplier.
    $client->postJson("/api/v1/supplier-portal/portal-users/{$this->owner->id}/suspend")->assertOk();
});

test('managing portal users is reserved to purchasing managers; other members of the module read only', function (): void {
    $payload = ['name' => 'Marta Rossi', 'email' => 'marta@fornitore.example', 'org_role' => 'QUALITY'];

    sqAct($this->accountant, $this->tenant)->postJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users", $payload)->assertForbidden();
    sqAct($this->accountant, $this->tenant)->postJson("/api/v1/supplier-portal/portal-users/{$this->owner->id}/suspend")->assertForbidden();
    sqAct($this->accountant, $this->tenant)->getJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users")->assertOk();

    $granted = sqMember($this->tenant, 'accountant', ['supplier_portal.portal_users']);
    sqAct($granted, $this->tenant)->postJson("/api/v1/supplier-portal/suppliers/{$this->supplier->id}/portal-users", $payload)->assertCreated();
});

test('the users of another company cannot be reached from the back office', function (): void {
    $foreign = sqTenant('Straniera');
    $foreignBuyer = sqMember($foreign, 'purchasing');
    $foreignSupplier = sqSupplier($foreign);
    $foreignUser = sqPortalUser($foreign, $foreignSupplier);

    sqAct($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/portal-users/{$foreignUser->id}/suspend")->assertNotFound();
    sqAct($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/suppliers/{$foreignSupplier->id}/portal-users", ['name' => 'X Y', 'email' => 'x@y.example', 'org_role' => 'ADMIN'])->assertNotFound();
    sqAct($foreignBuyer, $foreign)->getJson("/api/v1/supplier-portal/suppliers/{$foreignSupplier->id}/portal-users")->assertOk()->assertJsonCount(1, 'data');
});

test('an owner invites colleagues; only an owner makes owners; the other roles manage nobody', function (): void {
    $body = ['name' => 'Giulia Verdi', 'email' => 'giulia@fornitore.example', 'org_role' => 'ADMIN'];

    $admin = sqBearer($this->ownerToken)->postJson(SQ_SELF.'/org/users', $body)->assertCreated()->assertJsonPath('data.status', 'INVITED')->json('data');
    $adminToken = sqLoginToken('giulia@fornitore.example');
    expect(SupplierPortalUser::query()->withoutGlobalScopes()->findOrFail($admin['id'])->invited_by_portal_user_id)->toBe((string) $this->owner->id);

    sqBearer($adminToken)->postJson(SQ_SELF.'/org/users', [...$body, 'email' => 'owner2@fornitore.example', 'org_role' => 'OWNER'])->assertForbidden()->assertJsonPath('invalid_params.0.code', 'only_owner_manages_owners');
    sqBearer($adminToken)->postJson(SQ_SELF.'/org/users', [...$body, 'email' => 'acc@fornitore.example', 'org_role' => 'ACCOUNTING'])->assertCreated();
    sqBearer($adminToken)->postJson("/api/v1/supplier-self-service/org/users/{$this->owner->id}/suspend")->assertForbidden()->assertJsonPath('invalid_params.0.code', 'only_owner_manages_owners');
    sqBearer($adminToken)->putJson("/api/v1/supplier-self-service/org/users/{$this->owner->id}", ['org_role' => 'QUALITY'])->assertForbidden();

    $accountingToken = sqLoginToken('acc@fornitore.example');
    sqBearer($accountingToken)->getJson(SQ_SELF.'/org/users')->assertForbidden()->assertJsonPath('invalid_params.0.code', 'portal_user_admin_required');
    sqBearer($accountingToken)->postJson(SQ_SELF.'/org/users', $body)->assertForbidden();

    expect(collect(sqBearer($adminToken)->getJson(SQ_SELF.'/org/users')->assertOk()->json('data'))->pluck('org_role')->sort()->values()->all())->toBe(['ACCOUNTING', 'ADMIN', 'OWNER']);
});

test('users are updated, suspended and reactivated by their organisation, with the guards of a safe organisation', function (): void {
    $colleague = sqPortalUser($this->tenant, $this->supplier, 'LOGISTICS');
    $colleagueToken = sqLoginToken($colleague->email);
    $client = sqBearer($this->ownerToken);

    $client->putJson("/api/v1/supplier-self-service/org/users/{$colleague->id}", ['org_role' => 'QUALITY', 'name' => 'Nuovo Nome', 'locale' => 'fr'])->assertOk()
        ->assertJsonPath('data.org_role', 'QUALITY')->assertJsonPath('data.name', 'Nuovo Nome')->assertJsonPath('data.locale', 'fr');
    sqBearer($this->ownerToken)->putJson("/api/v1/supplier-self-service/org/users/{$colleague->id}", ['org_role' => 'BOSS'])->assertUnprocessable();

    sqBearer($this->ownerToken)->postJson("/api/v1/supplier-self-service/org/users/{$colleague->id}/suspend")->assertOk()->assertJsonPath('data.status', 'SUSPENDED');
    sqBearer($colleagueToken)->getJson(SQ_SELF.'/auth/session')->assertUnauthorized();
    sqBearer($this->ownerToken)->postJson("/api/v1/supplier-self-service/org/users/{$colleague->id}/reactivate")->assertOk()->assertJsonPath('data.status', 'ACTIVE');

    sqBearer($this->ownerToken)->postJson("/api/v1/supplier-self-service/org/users/{$this->owner->id}/suspend")->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'cannot_suspend_yourself');
    sqBearer($this->ownerToken)->putJson("/api/v1/supplier-self-service/org/users/{$this->owner->id}", ['org_role' => 'ADMIN'])->assertStatus(409)->assertJsonPath('invalid_params.0.code', 'last_owner');

    $second = sqPortalUser($this->tenant, $this->supplier, 'OWNER');
    sqBearer($this->ownerToken)->putJson("/api/v1/supplier-self-service/org/users/{$this->owner->id}", ['org_role' => 'ADMIN'])->assertOk();
    $secondToken = sqLoginToken($second->email);
    sqBearer($secondToken)->postJson("/api/v1/supplier-self-service/org/users/{$this->owner->id}/suspend")->assertOk();
});

test('an organisation never sees or changes the users of another supplier or company', function (): void {
    $otherSupplier = sqSupplier($this->tenant);
    $otherUser = sqPortalUser($this->tenant, $otherSupplier, 'OWNER');
    $foreign = sqTenant('Straniera');
    $foreignUser = sqPortalUser($foreign, sqSupplier($foreign), 'OWNER');
    $client = sqBearer($this->ownerToken);

    expect(collect($client->getJson(SQ_SELF.'/org/users')->assertOk()->json('data'))->pluck('id')->all())->toBe([(string) $this->owner->id]);

    foreach ([$otherUser, $foreignUser] as $stranger) {
        sqBearer($this->ownerToken)->postJson("/api/v1/supplier-self-service/org/users/{$stranger->id}/suspend")->assertNotFound();
        sqBearer($this->ownerToken)->putJson("/api/v1/supplier-self-service/org/users/{$stranger->id}", ['name' => 'Hacked'])->assertNotFound();
    }

    // The same address may exist for another supplier.
    sqBearer($this->ownerToken)->postJson(SQ_SELF.'/org/users', ['name' => 'Same Person', 'email' => $otherUser->email, 'org_role' => 'ADMIN'])->assertCreated();
});

test('the supplier dossier lists the checklist with status, countdown, criticality and the blocked orders warning', function (): void {
    $durc = sqRequirement($this->tenant, 'DURC', ['legal_reference' => 'D.M. 30/01/2015']);
    $iso = sqRequirement($this->tenant, 'ISO_9001', ['criticality' => 'WARNING', 'is_mandatory' => false, 'sort_order' => 20]);
    $insurance = sqRequirement($this->tenant, 'INSURANCE_RC', ['sort_order' => 30]);
    sqDocument($this->tenant, $this->supplier, $iso, 'accepted', '2028-03-25', ['reviewer_notes' => 'Internal note']);
    sqDocument($this->tenant, $this->supplier, $insurance, 'rejected', null, ['rejection_reason' => 'Policy expired', 'reviewer_notes' => 'Call the broker']);

    $data = sqBearer($this->ownerToken)->getJson(SQ_SELF.'/dossier')->assertOk()->json('data');
    $rows = collect($data['rows'])->keyBy('requirement.code');

    expect($data['blocked_orders_warning']['is_blocked'])->toBeTrue()->and($data['blocked_orders_warning']['message_key'])->toBe('SUPPLIER_QUALIFICATION.PORTAL.BLOCKED_WARNING')
        ->and(collect($data['blocked_orders_warning']['documents'])->pluck('reason', 'code')->all())->toBe(['DURC' => 'missing', 'INSURANCE_RC' => 'rejected'])
        ->and($data['summary']['completeness_percent'])->toBe('0.00')
        ->and($rows['DURC']['status'])->toBe('MISSING')->and($rows['DURC']['requirement']['legal_reference'])->toBe('D.M. 30/01/2015')->and($rows['DURC']['requirement']['criticality'])->toBe('BLOCKING')
        ->and($rows['ISO_9001']['status'])->toBe('APPROVED')->and($rows['ISO_9001']['days_to_expiry'])->toBe(15)->and($rows['ISO_9001']['is_blocking'])->toBeFalse()
        ->and($rows['INSURANCE_RC']['status'])->toBe('REJECTED')->and($rows['INSURANCE_RC']['document']['rejection_reason'])->toBe('Policy expired');

    // What the reviewers wrote for themselves never reaches the supplier.
    expect(json_encode($data))->not->toContain('Internal note')->not->toContain('Call the broker')->not->toContain('file_sha256')->not->toContain('reviewer_notes');
});

test('the supplier dossier shows no warning once every blocking document is valid, and hides the reasons of an override', function (): void {
    $durc = sqRequirement($this->tenant, 'DURC');
    sqDocument($this->tenant, $this->supplier, $durc, 'expired', '2028-02-01');
    $client = sqBearer($this->ownerToken);

    $blocked = $client->getJson(SQ_SELF.'/dossier')->assertOk()->json('data');
    expect($blocked['blocked_orders_warning']['is_blocked'])->toBeTrue()->and($blocked['blocked_orders_warning']['documents'][0]['reason'])->toBe('expired')
        ->and($blocked['rows'][0]['status'])->toBe('EXPIRED')->and($blocked['rows'][0]['days_to_expiry'])->toBe(-38);

    $admin = sqMember($this->tenant, 'admin');
    sqAct($admin, $this->tenant)->postJson('/api/v1/supplier-portal/compliance/overrides', ['supplier_id' => $this->supplier->id, 'scope' => 'BOTH', 'reason' => 'Confidential reason', 'expires_at' => '2028-03-20T12:00:00Z'])->assertCreated();

    $withOverride = sqBearer($this->ownerToken)->getJson(SQ_SELF.'/dossier')->assertOk()->json('data');
    expect($withOverride['blocked_orders_warning']['has_active_override'])->toBeTrue()->and(json_encode($withOverride))->not->toContain('Confidential reason');

});

test('a supplier user sends a document with its session, it waits for review, and the history shows every version', function (): void {
    $requirement = sqRequirement($this->tenant, 'DURC');
    sqOnboarding($this->tenant, $this->supplier, 'IT', 'approved');
    $client = sqBearer($this->ownerToken);
    $upload = static fn (string $name) => sqBearer(test()->ownerToken)->post(SQ_SELF.'/documents', ['requirement_id' => (string) $requirement->id, 'issued_at' => '2028-03-01', 'reference' => $name, 'file' => UploadedFile::fake()->create($name.'.pdf', 30, 'application/pdf')], ['Accept' => 'application/json']);

    $first = $upload('durc-1')->assertCreated()->assertJsonPath('data.verification_status', 'PENDING_REVIEW')->assertJsonPath('data.submitted_via', 'portal')->json('data');
    $this->travel(1)->second();
    $second = $upload('durc-2')->assertCreated()->json('data');

    $data = $client->getJson(SQ_SELF.'/dossier')->assertOk()->json('data');
    expect($data['rows'][0]['status'])->toBe('PENDING_REVIEW')->and($data['rows'][0]['document']['id'])->toBe($second['id']);

    $history = sqBearer($this->ownerToken)->getJson(SQ_SELF."/dossier/requirements/{$requirement->id}/history")->assertOk()->json('data');
    expect(collect($history)->pluck('id')->all())->toBe([$second['id'], $first['id']])->and(collect($history)->pluck('verification_status')->all())->toBe(['PENDING_REVIEW', 'SUPERSEDED']);

    // The reviewer approves: the supplier sees APPROVED, the countdown and no blocking warning.
    $reviewer = sqMember($this->tenant, 'quality');
    sqAct($reviewer, $this->tenant)->postJson("/api/v1/supplier-portal/documents/{$second['id']}/accept", ['expires_at' => '2028-06-30', 'reviewer_notes' => 'Verified online'])->assertOk();

    $approved = sqBearer($this->ownerToken)->getJson(SQ_SELF.'/dossier')->assertOk()->json('data');
    expect($approved['blocked_orders_warning']['is_blocked'])->toBeFalse()->and($approved['blocked_orders_warning']['message_key'])->toBeNull()
        ->and($approved['rows'][0]['status'])->toBe('APPROVED')->and($approved['rows'][0]['days_to_expiry'])->toBe(112)->and($approved['summary']['completeness_percent'])->toBe('100.00');

    sqBearer($this->ownerToken)->get(SQ_SELF."/dossier/documents/{$second['id']}/file")->assertOk()->assertHeader('X-Content-Type-Options', 'nosniff');
    expect(SupplierDocumentSubmission::query()->withoutGlobalScopes()->findOrFail($second['id'])->reviewer_notes)->toBe('Verified online');
});
