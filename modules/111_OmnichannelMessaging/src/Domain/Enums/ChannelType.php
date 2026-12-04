<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Enums;

enum ChannelType: string
{
    case WhatsAppCloudApiMeta = 'whatsapp_cloud_api_meta';
    case TelegramBot = 'telegram_bot';
    case SmsSwisscom = 'sms_swisscom';
    case SmsSkebby = 'sms_skebby';
    case SmsTwilio = 'sms_twilio';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /** The consent register works per family: one STOP on any SMS provider blocks all SMS. */
    public function family(): string
    {
        return match ($this) {
            self::WhatsAppCloudApiMeta => 'whatsapp',
            self::TelegramBot => 'telegram',
            self::SmsSwisscom, self::SmsSkebby, self::SmsTwilio => 'sms',
        };
    }

    public function isSms(): bool
    {
        return $this->family() === 'sms';
    }

    public function isWhatsApp(): bool
    {
        return $this === self::WhatsAppCloudApiMeta;
    }

    public function isTelegram(): bool
    {
        return $this === self::TelegramBot;
    }

    /** @return list<self> */
    public static function smsTypes(): array
    {
        return [self::SmsSwisscom, self::SmsSkebby, self::SmsTwilio];
    }

    /** @return list<string> */
    public static function smsValues(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::smsTypes());
    }
}
