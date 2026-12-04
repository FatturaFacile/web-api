<?php

declare(strict_types=1);

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Telecom\ComplianceContext;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;
use Modules\OmnichannelMessaging\Domain\Telecom\ItAgcomAliasSmsGdprStrategy;

function italianContext(array $overrides = []): ComplianceContext
{
    $values = array_merge([
        'phone' => '+393331234567', 'channel' => ChannelType::SmsSkebby, 'category' => MessageCategory::Utility, 'utility' => false, 'marketing' => false,
        'optedOut' => false, 'relationship' => true, 'alias' => 'ACMESRL', 'code' => 'AGCOM-2026-000123', 'numeric' => null,
    ], $overrides);

    return new ComplianceContext($values['phone'], $values['channel'], $values['category'], $values['utility'], $values['marketing'], $values['optedOut'], $values['relationship'], $values['alias'], $values['code'], $values['numeric']);
}

beforeEach(function (): void {
    $this->strategy = new ItAgcomAliasSmsGdprStrategy(new E164PhoneNumberNormalizer);
});

test('it serves +39 numbers and, without a number, Italian companies', function (): void {
    expect($this->strategy->supports('+393331234567', 'CH'))->toBeTrue()
        ->and($this->strategy->supports('+41791234567', 'IT'))->toBeFalse()
        ->and($this->strategy->supports(null, 'IT'))->toBeTrue()
        ->and($this->strategy->jurisdiction())->toBe('IT')
        ->and($this->strategy->code())->toBe('it_agcom');
});

test('a registered alias is used as the sender (AGCOM Delibera 42/13/CIR)', function (): void {
    $decision = $this->strategy->evaluate(italianContext());

    expect($decision->allowed)->toBeTrue()->and($decision->senderOverride)->toBe('ACMESRL')->and($decision->useNumericSender)->toBeFalse();
});

test('an unregistered alias falls back to the certified numeric sender with a warning', function (): void {
    $decision = $this->strategy->evaluate(italianContext(['code' => null, 'numeric' => '+393400000000']));

    expect($decision->allowed)->toBeTrue()
        ->and($decision->senderOverride)->toBe('+393400000000')
        ->and($decision->useNumericSender)->toBeTrue()
        ->and($decision->warnings)->toContain('it_alias_unregistered_numeric_fallback');
});

test('an unregistered alias without a numeric sender is blocked instead of spoofed', function (): void {
    $decision = $this->strategy->evaluate(italianContext(['code' => '', 'numeric' => null]));

    expect($decision->allowed)->toBeFalse()
        ->and($decision->reason)->toBe('it_alias_spoofing_blocked')
        ->and($decision->warnings)->toContain('it_alias_unregistered');
});

test('a malformed registration code does not count as registered', function (): void {
    expect($this->strategy->isAliasRegistered('x'))->toBeFalse()
        ->and($this->strategy->isAliasRegistered(null))->toBeFalse()
        ->and($this->strategy->isAliasRegistered('AGCOM-2026-000123'))->toBeTrue();
});

test('an SMS without an alias needs no registration, and other channels ignore the alias', function (): void {
    expect($this->strategy->evaluate(italianContext(['alias' => null, 'code' => null]))->allowed)->toBeTrue();

    $whatsApp = $this->strategy->evaluate(italianContext(['channel' => ChannelType::WhatsAppCloudApiMeta, 'code' => null]));

    expect($whatsApp->allowed)->toBeTrue()->and($whatsApp->senderOverride)->toBeNull();
});

test('transactional messages and marketing are kept apart (GDPR, Codice Privacy art. 130)', function (): void {
    $marketing = $this->strategy->evaluate(italianContext(['category' => MessageCategory::Marketing, 'utility' => true]));
    $consented = $this->strategy->evaluate(italianContext(['category' => MessageCategory::Marketing, 'marketing' => true]));
    $noRelationship = $this->strategy->evaluate(italianContext(['relationship' => false]));

    expect($marketing->allowed)->toBeFalse()->and($marketing->reason)->toBe('it_marketing_opt_in_required')
        ->and($consented->allowed)->toBeTrue()
        ->and($noRelationship->allowed)->toBeFalse()->and($noRelationship->reason)->toBe('it_no_relationship');
});

test('an opted out number and a landline are refused', function (): void {
    expect($this->strategy->evaluate(italianContext(['optedOut' => true]))->reason)->toBe('opted_out')
        ->and($this->strategy->evaluate(italianContext(['phone' => '+390612345678']))->reason)->toBe('it_not_mobile');
});

test('Italian unsubscribe words are understood together with STOP', function (): void {
    expect($this->strategy->isOptOutKeyword('STOP'))->toBeTrue()
        ->and($this->strategy->isOptOutKeyword('annulla'))->toBeTrue()
        ->and($this->strategy->isOptOutKeyword('Disiscrivi'))->toBeTrue()
        ->and($this->strategy->isOptOutKeyword('grazie'))->toBeFalse();
});
