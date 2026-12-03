<?php

declare(strict_types=1);

use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Telecom\ChUfcomLcsalOptInStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;
use Modules\OmnichannelMessaging\Domain\Telecom\GenericInternationalStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\ItAgcomAliasSmsGdprStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\SmsSegmentCalculator;
use Modules\OmnichannelMessaging\Domain\Telecom\TelecomStrategyResolver;

test('GSM texts count 160 characters for one segment and 153 per concatenated part', function (): void {
    $sms = new SmsSegmentCalculator;

    expect($sms->segments(''))->toBe(0)
        ->and($sms->segments(str_repeat('a', 160)))->toBe(1)
        ->and($sms->segments(str_repeat('a', 161)))->toBe(2)
        ->and($sms->segments(str_repeat('a', 306)))->toBe(2)
        ->and($sms->segments(str_repeat('a', 307)))->toBe(3);
});

test('extension characters such as the euro sign count twice in GSM', function (): void {
    $sms = new SmsSegmentCalculator;

    expect($sms->isGsm('Total 10 €'))->toBeTrue()
        ->and($sms->length('€'))->toBe(2)
        ->and($sms->segments(str_repeat('€', 80)))->toBe(1)
        ->and($sms->segments(str_repeat('€', 81)))->toBe(2);
});

test('one character outside GSM switches the whole text to UCS-2 with 70 and 67 characters per segment', function (): void {
    $sms = new SmsSegmentCalculator;

    expect($sms->isGsm('perché ç'))->toBeFalse()
        ->and($sms->segments(str_repeat('ç', 70)))->toBe(1)
        ->and($sms->segments(str_repeat('ç', 71)))->toBe(2)
        ->and($sms->segments(str_repeat('ç', 134)))->toBe(2)
        ->and($sms->segments(str_repeat('ç', 135)))->toBe(3);
});

test('a delivery status never moves backwards, and a late delivery beats a failure', function (): void {
    expect(DeliveryStatus::Read->rank())->toBeGreaterThan(DeliveryStatus::Delivered->rank())
        ->and(DeliveryStatus::Delivered->rank())->toBeGreaterThan(DeliveryStatus::Failed->rank())
        ->and(DeliveryStatus::Failed->rank())->toBeGreaterThan(DeliveryStatus::Sent->rank())
        ->and(DeliveryStatus::Sent->rank())->toBeGreaterThan(DeliveryStatus::Queued->rank())
        ->and(DeliveryStatus::Replied->rank())->toBeGreaterThan(DeliveryStatus::Read->rank())
        ->and(DeliveryStatus::Delivered->isDeliveredOrBeyond())->toBeTrue()
        ->and(DeliveryStatus::Failed->isDeliveredOrBeyond())->toBeFalse();
});

test('channel types belong to a family, and the three SMS providers share one', function (): void {
    expect(ChannelType::SmsSwisscom->family())->toBe('sms')
        ->and(ChannelType::SmsSkebby->isSms())->toBeTrue()
        ->and(ChannelType::SmsTwilio->family())->toBe('sms')
        ->and(ChannelType::WhatsAppCloudApiMeta->family())->toBe('whatsapp')
        ->and(ChannelType::TelegramBot->isTelegram())->toBeTrue()
        ->and(ChannelType::smsValues())->toBe(['sms_swisscom', 'sms_skebby', 'sms_twilio']);
});

test('only marketing is not transactional', function (): void {
    expect(MessageCategory::Utility->isTransactional())->toBeTrue()
        ->and(MessageCategory::Authentication->isTransactional())->toBeTrue()
        ->and(MessageCategory::Marketing->isTransactional())->toBeFalse();
});

test('the resolver picks the strategy from the country prefix, then from the country of the company', function (): void {
    $phones = new E164PhoneNumberNormalizer;
    $resolver = new TelecomStrategyResolver(new ChUfcomLcsalOptInStrategy($phones), new ItAgcomAliasSmsGdprStrategy($phones), new GenericInternationalStrategy);

    expect($resolver->resolve('+41791234567', 'IT'))->toBeInstanceOf(ChUfcomLcsalOptInStrategy::class)
        ->and($resolver->resolve('+393331234567', 'CH'))->toBeInstanceOf(ItAgcomAliasSmsGdprStrategy::class)
        ->and($resolver->resolve('+491711234567', 'CH'))->toBeInstanceOf(GenericInternationalStrategy::class)
        ->and($resolver->resolve(null, 'CH'))->toBeInstanceOf(ChUfcomLcsalOptInStrategy::class)
        ->and($resolver->resolve(null, 'IT'))->toBeInstanceOf(ItAgcomAliasSmsGdprStrategy::class)
        ->and($resolver->resolve(null, 'DE'))->toBeInstanceOf(GenericInternationalStrategy::class);
});
