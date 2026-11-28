<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Commands;

/**
 * Express walk-in intake: device, customer, waivers, signature, encrypted unlock credentials and the intake checklist in one go.
 */
final readonly class CreateExpressRepairIntakeAndEncryptPasscodeCommand
{
    /**
     * @param  array<string, mixed>  $checklist  result per test point
     * @param  list<int>|null  $patternNodes
     */
    public function __construct(
        public string $customerName,
        public ?string $customerPhone,
        public ?string $customerEmail,
        public string $customerLocale,
        public ?string $contactId,
        public string $notifyChannel,
        public string $deviceType,
        public ?string $deviceBrand,
        public ?string $deviceModel,
        public string $imeiOrSerial,
        public string $fmiStatus,
        public string $damageType,
        public ?string $problemDescription,
        public bool $liquidDamageNoWarranty,
        public bool $untestableOnIntake,
        public ?string $passcode,
        public ?array $patternNodes,
        public bool $autoWipeOnPickup,
        public ?string $esdTrayNumber,
        public ?string $loanerDeviceId,
        public ?string $signatureImage,
        public ?string $signatureIp,
        public ?int $promisedMinutes,
        public float $quotedAmount,
        public string $currency,
        public ?string $dealerAccountId,
        public array $checklist,
        public ?int $batteryHealthPercent,
        public ?string $cosmeticNotes,
        public ?string $actorId,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromValidated(array $data, ?string $actorId, ?string $ip): self
    {
        return new self(
            customerName: (string) $data['customer_name'],
            customerPhone: $data['customer_phone'] ?? null,
            customerEmail: $data['customer_email'] ?? null,
            customerLocale: (string) ($data['customer_locale'] ?? 'it'),
            contactId: $data['contact_id'] ?? null,
            notifyChannel: (string) ($data['notify_channel'] ?? 'sms'),
            deviceType: (string) ($data['device_type'] ?? 'SMARTPHONE'),
            deviceBrand: $data['device_brand'] ?? null,
            deviceModel: $data['device_model'] ?? null,
            imeiOrSerial: (string) $data['imei_or_serial'],
            fmiStatus: (string) ($data['fmi_status'] ?? 'UNKNOWN'),
            damageType: (string) ($data['damage_type'] ?? 'OTHER'),
            problemDescription: $data['problem_description'] ?? null,
            liquidDamageNoWarranty: (bool) ($data['liquid_damage_no_warranty'] ?? false),
            untestableOnIntake: (bool) ($data['untestable_on_intake_blank_screen'] ?? false),
            passcode: $data['passcode'] ?? null,
            patternNodes: isset($data['pattern']) ? array_map('intval', (array) $data['pattern']) : null,
            autoWipeOnPickup: (bool) ($data['auto_wipe_on_pickup'] ?? true),
            esdTrayNumber: $data['esd_tray_number'] ?? null,
            loanerDeviceId: $data['loaner_device_id'] ?? null,
            signatureImage: $data['signature_image'] ?? null,
            signatureIp: $ip,
            promisedMinutes: isset($data['promised_minutes']) ? (int) $data['promised_minutes'] : null,
            quotedAmount: (float) ($data['quoted_amount'] ?? 0),
            currency: (string) ($data['currency'] ?? 'EUR'),
            dealerAccountId: $data['b2b_dealer_account_id'] ?? null,
            checklist: (array) ($data['checklist'] ?? []),
            batteryHealthPercent: isset($data['battery_health_percent']) ? (int) $data['battery_health_percent'] : null,
            cosmeticNotes: $data['cosmetic_notes'] ?? null,
            actorId: $actorId,
        );
    }
}
