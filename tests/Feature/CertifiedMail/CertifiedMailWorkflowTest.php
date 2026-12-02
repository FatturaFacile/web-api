<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\CertifiedMailNlpGateway\Application\Services\EscalationService;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;
use Modules\CertifiedMailNlpGateway\Events\CertifiedMessageEscalated;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use Modules\CertifiedMailNlpGateway\Notifications\CertifiedMessageEscalatedNotification;
use Modules\CRM\Models\Activity;

require_once __DIR__.'/CertifiedMailSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    cmSetUp($this);
    cmFakeVerifier();
    $this->account = cmAccount($this);
});

/**
 * A garnishment: immediate effect, critical from the first minute.
 */
function cmGarnishment(object $test, string $id = 'g1@pec.aruba.it'): string
{
    return cmIngest($test, $test->account, cmPecEnvelope(['id' => $id, 'date' => '18/01/2027', 'time' => '10:00:00', 'subject' => 'Pignoramento', 'body' => 'Atto di pignoramento presso terzi. Il terzo pignorato è tenuto a versare le somme. Importo 5.300,00 euro.']));
}

test('taking charge assigns the act, marks the deadlines acknowledged and moves the task to the person', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());

    $this->postJson(CM_API.'/messages/'.$id.'/acknowledge')->assertOk()->assertJsonPath('data.triage_status', 'in_progress')->assertJsonPath('data.assigned_user.id', (string) $this->actor->id);

    $message = CertifiedMessage::query()->findOrFail($id);
    expect($message->acknowledged_at)->not->toBeNull()->and($message->acknowledged_by)->toBe((string) $this->actor->id)->and($message->taken_charge_at)->not->toBeNull();
    expect(ExtractedLegalDeadline::query()->whereNull('acknowledged_at')->count())->toBe(0);
    expect(Activity::query()->first()->assigned_user_id)->toBe((string) $this->actor->id);
});

test('an act can be assigned to a member of the company or a role and not to a stranger', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $colleague = nuUserForCertifiedMail($this, 'accountant');

    $this->postJson(CM_API.'/messages/'.$id.'/assign', ['user_id' => (string) $colleague->id])->assertOk()->assertJsonPath('data.triage_status', 'assigned')->assertJsonPath('data.assigned_user.id', (string) $colleague->id);
    $this->postJson(CM_API.'/messages/'.$id.'/assign', ['role' => 'operations_manager'])->assertOk()->assertJsonPath('data.assigned_role', 'operations_manager');

    $stranger = User::create(['name' => 'Stranger', 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $this->postJson(CM_API.'/messages/'.$id.'/assign', ['user_id' => (string) $stranger->id])->assertUnprocessable()->assertJsonPath('code', 'assignee_not_member');
    $this->postJson(CM_API.'/messages/'.$id.'/assign', [])->assertUnprocessable();
});

function nuUserForCertifiedMail(object $test, string $role): User
{
    $previous = $test->actor;
    $user = treasuryActor($test, $role);
    treasuryActAs($test, $previous);

    return $user;
}

test('the message is linked by hand to a customer, supplier or case and the link can be removed', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $supplier = Contact::factory()->create(['tenant_id' => $this->tenant->id, 'type' => 'supplier', 'company_name' => 'Fornitore Uno']);
    $foreign = Contact::withoutGlobalScopes()->create(['tenant_id' => $this->otherTenant->id, 'type' => 'customer', 'company_name' => 'Estraneo']);

    $this->postJson(CM_API.'/messages/'.$id.'/link-entity', ['entity_type' => 'supplier', 'entity_id' => (string) $supplier->id])->assertOk()
        ->assertJsonPath('data.linked_entity.type', 'supplier')->assertJsonPath('data.linked_entity.label', 'Fornitore Uno');
    expect(CertifiedMessage::query()->findOrFail($id)->link_method)->toBe('manual');

    $this->postJson(CM_API.'/messages/'.$id.'/link-entity', ['entity_type' => 'customer', 'entity_id' => (string) $foreign->id])->assertUnprocessable()->assertJsonPath('code', 'entity_not_found');
    $this->postJson(CM_API.'/messages/'.$id.'/link-entity', ['entity_type' => 'supplier', 'entity_id' => null])->assertOk()->assertJsonPath('data.linked_entity', null);
    $this->getJson(CM_API.'/entity-lookup?type=supplier&q=fornitore')->assertOk()->assertJsonCount(1, 'data');
});

test('the entity lookup finds the customers by name', function (): void {
    Contact::factory()->create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Rossi Costruzioni']);

    $this->getJson(CM_API.'/entity-lookup?type=customer&q=rossi')->assertOk()->assertJsonPath('data.0.label', 'Rossi Costruzioni');
    $this->getJson(CM_API.'/entity-lookup?type=banana')->assertUnprocessable();
});

test('an act can be archived or marked as a false positive', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());

    $this->postJson(CM_API.'/messages/'.$id.'/triage', ['triage_status' => 'false_positive'])->assertOk()->assertJsonPath('data.triage_status', 'false_positive');
    $this->postJson(CM_API.'/messages/'.$id.'/triage', ['triage_status' => 'nonsense'])->assertUnprocessable();
    $this->getJson(CM_API.'/messages?triage_status=false_positive')->assertOk()->assertJsonCount(1, 'data');
});

test('a deadline is resolved with a note and its task is completed', function (): void {
    $id = cmIngest($this, $this->account, cmPecEnvelope());
    $deadline = ExtractedLegalDeadline::query()->firstOrFail();

    $this->postJson(CM_API.'/deadlines/'.$deadline->id.'/resolve', ['resolution_note' => 'Ricorso depositato'])->assertOk()
        ->assertJsonPath('data.status', 'resolved')->assertJsonPath('data.resolution_note', 'Ricorso depositato');

    expect(Activity::query()->findOrFail($deadline->task_id)->status)->toBe('completed')->and(CertifiedMessage::query()->findOrFail($id)->urgency_level)->toBeNull();
    $this->getJson(CM_API.'/deadlines?status=open')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(CM_API.'/deadlines?status=resolved')->assertOk()->assertJsonCount(1, 'data');
});

test('the traffic light turns as the days pass and the dashboard counts every colour', function (): void {
    cmIngest($this, $this->account, cmPecEnvelope());
    $deadline = ExtractedLegalDeadline::query()->firstOrFail();
    expect($deadline->urgency_level)->toBe(UrgencyLevel::NormalGreen);

    $this->travelTo('2027-03-05 09:00:00');
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.urgency.warning_amber', 1)->assertJsonPath('data.urgency.normal_green', 0);

    $this->travelTo('2027-03-12 09:00:00');
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.urgency.critical_red', 1);
    expect(CertifiedMessage::query()->firstOrFail()->urgency_level)->toBe(UrgencyLevel::CriticalRed);

    $this->travelTo('2027-03-20 09:00:00');
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.urgency.expired_black', 1)->assertJsonPath('data.overdue_deadlines', 1);
    $this->getJson(CM_API.'/deadlines?urgency_level=expired_black')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.days_remaining', -4);
});

test('an act nobody took charge of is escalated to the managers after 24 hours and not before', function (): void {
    Notification::fake();
    Event::fake([CertifiedMessageEscalated::class]);
    $manager = nuUserForCertifiedMail($this, 'admin');
    $id = cmIngest($this, $this->account, cmPecEnvelope(['date' => '18/01/2027', 'time' => '10:00:00']));

    $this->travelTo('2027-01-18 20:00:00');
    expect(app(EscalationService::class)->run())->toBe(0);

    $this->travelTo('2027-01-19 12:00:00');
    expect(app(EscalationService::class)->run())->toBe(1);

    $message = CertifiedMessage::query()->findOrFail($id);
    expect($message->escalation_level)->toBe(1)->and($message->escalated_at)->not->toBeNull()->and($message->escalated_to_user_ids)->toContain((string) $manager->id);
    Notification::assertSentTo($manager, CertifiedMessageEscalatedNotification::class);
    Event::assertDispatched(CertifiedMessageEscalated::class);

    // The same level is reported once; the next 24 hours raise the level.
    expect(app(EscalationService::class)->run())->toBe(0);
    $this->travelTo('2027-01-20 12:00:00');
    expect(app(EscalationService::class)->run())->toBe(1)->and($message->refresh()->escalation_level)->toBe(2);
});

test('a garnishment is escalated at once and taking charge stops the escalation', function (): void {
    Notification::fake();
    $manager = nuUserForCertifiedMail($this, 'owner');
    $id = cmGarnishment($this);

    expect(CertifiedMessage::query()->findOrFail($id)->urgency_level)->toBe(UrgencyLevel::CriticalRed);
    $this->artisan('certified-mail:check-escalations')->assertSuccessful();

    expect(CertifiedMessage::query()->findOrFail($id)->escalation_level)->toBe(1);
    Notification::assertSentTo($manager, CertifiedMessageEscalatedNotification::class);
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.escalated_over_24h', 1);

    $this->postJson(CM_API.'/messages/'.$id.'/acknowledge')->assertOk();
    $this->travelTo('2027-01-25 09:00:00');
    expect(app(EscalationService::class)->run())->toBe(0);
    $this->getJson(CM_API.'/dashboard-stats')->assertOk()->assertJsonPath('data.escalated_over_24h', 0);
});

test('an ordinary communication is never escalated', function (): void {
    Notification::fake();
    nuUserForCertifiedMail($this, 'owner');
    cmIngest($this, $this->account, cmPecEnvelope(['subject' => 'Riunione', 'body' => 'Gentile cliente, la riunione è confermata per giovedì. Cordiali saluti.']));

    $this->travelTo('2027-02-10 09:00:00');

    expect(app(EscalationService::class)->run())->toBe(0);
    Notification::assertNothingSent();
});

test('the inbox filters by category, urgency, linked entity, date and escalation and sorts by the next deadline', function (): void {
    cmIngest($this, $this->account, cmPecEnvelope(['id' => 'a@pec.aruba.it']));
    cmGarnishment($this, 'b@pec.aruba.it');

    $this->getJson(CM_API.'/messages?act_category=third_party_garnishment')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CM_API.'/messages?urgency_level=critical_red')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CM_API.'/messages?provider_type=pec_it&direction=inbound')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(CM_API.'/messages?provider_type=incamail_ch')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(CM_API.'/messages?date_from=2027-01-16')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CM_API.'/messages?date_from=2027-01-15&date_to=2027-01-15')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CM_API.'/messages?account_id='.$this->account->id.'&sort=next_due_at')->assertOk()->assertJsonPath('data.0.act_category', 'third_party_garnishment');
    $this->getJson(CM_API.'/messages?per_page=1')->assertOk()->assertJsonPath('meta.total', 2)->assertJsonPath('meta.last_page', 2);
});
