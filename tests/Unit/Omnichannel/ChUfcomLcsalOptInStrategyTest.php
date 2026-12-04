<?php

declare(strict_types=1);

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Telecom\ChUfcomLcsalOptInStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\ComplianceContext;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;

function swissContext(array $overrides = []): ComplianceContext
{
    $values = array_merge([
        'phone' => '+41791234567', 'channel' => ChannelType::WhatsAppCloudApiMeta, 'category' => MessageCategory::Utility, 'utility' => false,
        'marketing' => false, 'optedOut' => false, 'relationship' => true, 'alias' => null,
    ], $overrides);

    return new ComplianceContext($values['phone'], $values['channel'], $values['category'], $values['utility'], $values['marketing'], $values['optedOut'], $values['relationship'], $values['alias']);
}

beforeEach(function (): void {
    $this->strategy = new ChUfcomLcsalOptInStrategy(new E164PhoneNumberNormalizer);
});

test('it serves +41 numbers and, without a number, Swiss companies', function (): void {
    expect($this->strategy->supports('+41791234567', 'IT'))->toBeTrue()
        ->and($this->strategy->supports('+393331234567', 'CH'))->toBeFalse()
        ->and($this->strategy->supports(null, 'CH'))->toBeTrue()
        ->and($this->strategy->supports(null, 'IT'))->toBeFalse()
        ->and($this->strategy->jurisdiction())->toBe('CH')
        ->and($this->strategy->code())->toBe('ch_ufcom_lcsl');
});

test('transactional messages to a customer are allowed without any opt-in', function (): void {
    foreach ([MessageCategory::Utility, MessageCategory::Authentication] as $category) {
        expect($this->strategy->evaluate(swissContext(['category' => $category]))->allowed)->toBeTrue($category->value);
    }
});

test('a transactional message without a customer relationship or opt-in is refused', function (): void {
    $decision = $this->strategy->evaluate(swissContext(['relationship' => false]));

    expect($decision->allowed)->toBeFalse()->and($decision->reason)->toBe('ch_no_relationship');
    expect($this->strategy->evaluate(swissContext(['relationship' => false, 'utility' => true]))->allowed)->toBeTrue();
});

test('marketing needs the explicit opt-in of the recipient (UCA art. 3 para. 1 let. o, nLPD)', function (): void {
    $refused = $this->strategy->evaluate(swissContext(['category' => MessageCategory::Marketing]));
    $allowed = $this->strategy->evaluate(swissContext(['category' => MessageCategory::Marketing, 'marketing' => true]));

    expect($refused->allowed)->toBeFalse()->and($refused->reason)->toBe('ch_marketing_opt_in_required')
        ->and($allowed->allowed)->toBeTrue();
});

test('a transactional opt-in does not cover marketing', function (): void {
    expect($this->strategy->evaluate(swissContext(['category' => MessageCategory::Marketing, 'utility' => true]))->allowed)->toBeFalse();
});

test('an opted out number is never contacted, whatever the category', function (): void {
    foreach (MessageCategory::cases() as $category) {
        $decision = $this->strategy->evaluate(swissContext(['category' => $category, 'optedOut' => true, 'marketing' => true, 'utility' => true]));

        expect($decision->allowed)->toBeFalse($category->value)->and($decision->reason)->toBe('opted_out');
    }
});

test('SMS and WhatsApp only go to Swiss mobile numbers', function (): void {
    $landline = $this->strategy->evaluate(swissContext(['phone' => '+41441234567']));
    $sms = $this->strategy->evaluate(swissContext(['phone' => '+41581234567', 'channel' => ChannelType::SmsSwisscom]));
    $telegram = $this->strategy->evaluate(swissContext(['phone' => null, 'channel' => ChannelType::TelegramBot]));

    expect($landline->allowed)->toBeFalse()->and($landline->reason)->toBe('ch_not_mobile')
        ->and($sms->allowed)->toBeFalse()
        ->and($telegram->allowed)->toBeTrue();
});

test('an alphanumeric sender longer than eleven characters is flagged', function (): void {
    $decision = $this->strategy->evaluate(swissContext(['channel' => ChannelType::SmsSwisscom, 'alias' => 'A VERY LONG SENDER']));

    expect($decision->allowed)->toBeTrue()->and($decision->warnings)->toContain('ch_sender_id_invalid');
});

test('STOP, STOPP and ARRET unsubscribe, with any case, accents and punctuation', function (string $text, bool $expected): void {
    expect($this->strategy->isOptOutKeyword($text))->toBe($expected);
})->with([
    ['STOP', true],
    ['stop', true],
    ['  Stopp! ', true],
    ['ARRET', true],
    ['Arrêt', true],
    ['unsubscribe', true],
    ['stop sending me this', false],
    ['thanks', false],
    ['', false],
]);

test('keywords of the account are added to the ones of the country', function (): void {
    expect($this->strategy->isOptOutKeyword('BASTA', ['basta']))->toBeTrue()
        ->and($this->strategy->isOptOutKeyword('BASTA'))->toBeFalse();
});
