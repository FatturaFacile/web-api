<?php

declare(strict_types=1);

use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;

require_once __DIR__.'/OmnichannelSupport.php';

beforeEach(function (): void {
    omniSetUp($this);
    $this->account = omniAccount($this->tenant);
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function omniTemplatePayload(string $accountId, array $overrides = []): array
{
    return array_merge([
        'account_id' => $accountId,
        'template_code' => 'appointment_confirm',
        'external_template_name' => 'appointment_confirm_v1',
        'category' => 'utility',
        'locale_code' => 'de-CH',
        'header_media_type' => 'none',
        'body_text' => 'Hallo {{1}}, Ihr Termin am {{2}} um {{3}}.',
        'body_placeholders_schema' => [
            ['index' => 1, 'key' => 'customer', 'label' => 'Kunde', 'source' => 'contact.first_name'],
            ['index' => 2, 'key' => 'date', 'label' => 'Datum', 'source' => 'entity.date'],
            ['index' => 3, 'key' => 'time', 'label' => 'Zeit', 'source' => 'entity.time'],
        ],
        'interactive_buttons' => [
            ['id' => 'CONFIRM_APPOINTMENT', 'type' => 'quick_reply', 'label' => 'Bestätigen'],
            ['id' => 'RESCHEDULE_APPOINTMENT', 'type' => 'quick_reply', 'label' => 'Verschieben'],
        ],
    ], $overrides);
}

test('a manager creates a template, which starts as a draft', function (): void {
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id))->assertCreated()
        ->assertJsonPath('data.approval_status', 'draft')
        ->assertJsonPath('data.locale_code', 'de-CH')
        ->assertJsonPath('data.interactive_buttons.1.id', 'RESCHEDULE_APPOINTMENT')
        ->assertJsonPath('data.channel_type', 'whatsapp_cloud_api_meta');
});

test('placeholders must run from 1 without gaps', function (): void {
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id, ['body_text' => 'Hallo {{1}} und {{3}}']))->assertUnprocessable()->assertJsonValidationErrors(['body_text']);
});

test('the language, category, buttons and button count are validated', function (): void {
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id, ['locale_code' => 'es-ES']))->assertUnprocessable()->assertJsonValidationErrors(['locale_code']);
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id, ['category' => 'spam']))->assertUnprocessable()->assertJsonValidationErrors(['category']);

    $buttons = array_map(fn (int $n): array => ['id' => 'BTN_'.$n, 'type' => 'quick_reply', 'label' => 'B'.$n], [1, 2, 3, 4]);
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id, ['interactive_buttons' => $buttons]))->assertUnprocessable()->assertJsonValidationErrors(['interactive_buttons']);
});

test('a template code is unique per account and language', function (): void {
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id))->assertCreated();
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id))->assertUnprocessable()->assertJsonValidationErrors(['template_code']);
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id, ['locale_code' => 'fr-CH']))->assertCreated();
});

test('a template cannot be created on the account of another company', function (): void {
    $foreign = omniAccount($this->otherTenant);

    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($foreign->id))->assertUnprocessable()->assertJsonValidationErrors(['account_id']);
});

test('editing the text of an approved template sends it back to draft, editing the flag does not', function (): void {
    $template = omniTemplate($this->tenant, $this->account);

    $this->putJson(OMNI_API.'/templates/'.$template->id, ['is_active' => false])->assertOk()->assertJsonPath('data.approval_status', 'approved');
    $this->putJson(OMNI_API.'/templates/'.$template->id, ['body_text' => 'Nuovo testo {{1}}'])->assertOk()->assertJsonPath('data.approval_status', 'draft');
    $this->putJson(OMNI_API.'/templates/'.$template->id, ['body_text' => 'Testo {{1}}', 'approval_status' => 'pending_approval'])->assertOk()->assertJsonPath('data.approval_status', 'pending_approval');
});

test('a template is listed with filters, shown and deleted inside the company only', function (): void {
    $template = omniTemplate($this->tenant, $this->account, ['locale_code' => 'fr-CH', 'approval_status' => 'draft']);
    omniTemplate($this->tenant, $this->account, ['locale_code' => 'it-CH']);
    $foreign = omniTemplate($this->otherTenant, omniAccount($this->otherTenant));

    $this->getJson(OMNI_API.'/templates')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(OMNI_API.'/templates?locale_code=fr-CH')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.id', $template->id);
    $this->getJson(OMNI_API.'/templates?approval_status=approved')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(OMNI_API.'/templates/'.$foreign->id)->assertNotFound();
    $this->putJson(OMNI_API.'/templates/'.$foreign->id, ['is_active' => false])->assertNotFound();

    $this->deleteJson(OMNI_API.'/templates/'.$template->id)->assertOk();
    expect(ApprovedMessageTemplate::query()->find($template->id))->toBeNull();
});

test('the live preview fills the variables and keeps the missing placeholders visible', function (): void {
    $template = omniTemplate($this->tenant, $this->account);

    $this->postJson(OMNI_API.'/templates/preview', ['template_id' => $template->id, 'variables' => ['1' => 'Anna', '3' => 'CHF 108.10']])->assertOk()
        ->assertJsonPath('data.rendered_body', 'Buongiorno Anna, fattura {{2}} di CHF 108.10.')
        ->assertJsonPath('data.buttons.0.id', 'PAY_NOW_TWINT_STRIPE');

    $this->postJson(OMNI_API.'/templates/preview', ['body_text' => 'Ciao {{1}}', 'variables' => ['1' => 'Luca'], 'interactive_buttons' => [['id' => 'OK', 'type' => 'quick_reply', 'label' => 'Ok']]])->assertOk()
        ->assertJsonPath('data.rendered_body', 'Ciao Luca')->assertJsonPath('data.buttons.0.label', 'Ok');

    $this->postJson(OMNI_API.'/templates/preview', [])->assertUnprocessable();
});

test('people who talk to customers read the templates but only managers change them', function (): void {
    $template = omniTemplate($this->tenant, $this->account);
    treasuryActor($this, 'sales');

    $this->getJson(OMNI_API.'/templates')->assertOk()->assertJsonPath('meta.total', 1);
    $this->postJson(OMNI_API.'/templates/preview', ['template_id' => $template->id])->assertOk();
    $this->postJson(OMNI_API.'/templates', omniTemplatePayload($this->account->id))->assertForbidden();
    $this->putJson(OMNI_API.'/templates/'.$template->id, ['is_active' => false])->assertForbidden();
    $this->deleteJson(OMNI_API.'/templates/'.$template->id)->assertForbidden();
});
