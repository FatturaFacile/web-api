<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\ElectronicsRepair\Application\Commands\CreateExpressRepairIntakeAndEncryptPasscodeCommand;
use Modules\ElectronicsRepair\Application\Services\CredentialVault;
use Modules\ElectronicsRepair\Application\Services\ImeiLookupService;
use Modules\ElectronicsRepair\Application\Services\NumberSequence;
use Modules\ElectronicsRepair\Domain\Enums\ChecklistPhase;
use Modules\ElectronicsRepair\Domain\Enums\DamageType;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Domain\ValueObjects\DiagnosticPoints;
use Modules\ElectronicsRepair\Domain\ValueObjects\ImeiNumber;
use Modules\ElectronicsRepair\Domain\ValueObjects\UnlockPattern;
use Modules\ElectronicsRepair\Models\DiagnosticChecklist;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use Modules\ElectronicsRepair\Models\RepairTicket;

/**
 * The 45 second walk-in intake: validates the identifier (Luhn), the waivers and the signature, encrypts the unlock credentials, stores the
 * intake checklist, assigns the ESD tray and the optional loaner and opens the ticket.
 */
final class IntakeHandler
{
    private const int MAX_TRAYS = 99;

    public function __construct(
        private readonly CredentialVault $vault,
        private readonly ImeiLookupService $lookup,
        private readonly NumberSequence $numbers,
    ) {}

    /**
     * @throws RepairException invalid_imei, liquid_waiver_required, signature_required, invalid_pattern, intake_checklist_incomplete, esd_tray_in_use, no_free_tray, loaner_unavailable
     */
    public function handle(CreateExpressRepairIntakeAndEncryptPasscodeCommand $command): RepairTicket
    {
        $imei = ImeiNumber::from($command->imeiOrSerial);

        if (! $imei->isAcceptable()) {
            throw RepairException::because('invalid_imei');
        }

        if ($command->damageType === DamageType::LIQUID->value && ! $command->liquidDamageNoWarranty) {
            throw RepairException::because('liquid_waiver_required');
        }

        if ($command->signatureImage === null || $command->signatureImage === '') {
            throw RepairException::because('signature_required');
        }

        $pattern = null;

        if ($command->patternNodes !== null && $command->patternNodes !== []) {
            $pattern = UnlockPattern::tryFrom($command->patternNodes) ?? throw RepairException::because('invalid_pattern');
        }

        $results = DiagnosticPoints::sanitize($command->checklist);
        $missing = DiagnosticPoints::missing($results);

        if (! $command->untestableOnIntake && $missing !== []) {
            throw RepairException::because('intake_checklist_incomplete', ['missing' => count($missing)]);
        }

        $known = $imei->luhnValid ? $this->lookup->lookup($imei->value) : null;

        for ($attempt = 1; ; $attempt++) {
            try {
                return DB::transaction(fn (): RepairTicket => $this->open($command, $imei, $pattern, $results, $known['brand'] ?? null, $known['model'] ?? null));
            } catch (UniqueConstraintViolationException $exception) {
                if ($attempt >= 3) {
                    throw $exception;
                }
            }
        }
    }

    /**
     * @param  array<string, string>  $results
     */
    private function open(CreateExpressRepairIntakeAndEncryptPasscodeCommand $command, ImeiNumber $imei, ?UnlockPattern $pattern, array $results, ?string $knownBrand, ?string $knownModel): RepairTicket
    {
        $tray = $this->tray($command->esdTrayNumber);
        $now = Carbon::now();
        $express = $command->promisedMinutes !== null;

        $ticket = new RepairTicket([
            'ticket_number' => $this->numbers->next(RepairTicket::class, 'ticket_number', 'RP'),
            'tracking_token' => Str::random(40),
            'contact_id' => $command->contactId,
            'customer_name' => $command->customerName,
            'customer_phone' => $command->customerPhone,
            'customer_email' => $command->customerEmail,
            'customer_locale' => $command->customerLocale,
            'notify_channel' => $command->notifyChannel,
            'device_type' => $command->deviceType,
            'device_brand' => $command->deviceBrand ?? $knownBrand,
            'device_model' => $command->deviceModel ?? $knownModel,
            'imei_or_serial' => $imei->value,
            'imei_valid' => $imei->isImei && $imei->luhnValid,
            'fmi_status' => $command->fmiStatus,
            'damage_type' => $command->damageType,
            'problem_description' => $command->problemDescription,
            'liquid_damage_no_warranty' => $command->liquidDamageNoWarranty,
            'untestable_on_intake_blank_screen' => $command->untestableOnIntake,
            'auto_wipe_on_pickup' => $command->autoWipeOnPickup,
            'esd_tray_number' => $tray,
            'customer_signature_data' => json_encode([
                'image' => $command->signatureImage,
                'signed_at' => $now->toIso8601String(),
                'ip' => $command->signatureIp,
                'waivers' => ['liquid_damage_no_warranty' => $command->liquidDamageNoWarranty, 'untestable_on_intake' => $command->untestableOnIntake],
            ], JSON_THROW_ON_ERROR),
            'promised_minutes' => $command->promisedMinutes,
            'estimated_completion_at' => $express ? $now->copy()->addMinutes((int) $command->promisedMinutes) : null,
            'status' => TicketStatus::INTAKE->value,
            'quoted_amount' => $command->quotedAmount,
            'currency' => $command->currency,
            'b2b_dealer_account_id' => $command->dealerAccountId,
            'intake_at' => $now,
            'created_by' => $command->actorId,
        ]);
        $this->vault->seal($ticket, $command->passcode, $pattern);
        $ticket->save();

        DiagnosticChecklist::query()->create([
            'ticket_id' => $ticket->id,
            'phase' => ChecklistPhase::INTAKE->value,
            'results' => $results,
            'battery_health_percent' => $command->batteryHealthPercent,
            'cosmetic_notes' => $command->cosmeticNotes,
            'bypassed' => $command->untestableOnIntake && ! DiagnosticPoints::isComplete($results),
            'bypass_reason' => $command->untestableOnIntake && ! DiagnosticPoints::isComplete($results) ? 'untestable_on_intake' : null,
            'completed_at' => $now,
            'completed_by' => $command->actorId,
        ]);

        if ($command->loanerDeviceId !== null) {
            $this->assignLoaner($ticket, $command->loanerDeviceId, $now);
        }

        return $ticket->refresh();
    }

    private function tray(?string $requested): string
    {
        $used = RepairTicket::query()->whereNotIn('status', [TicketStatus::DELIVERED->value, TicketStatus::ABANDONED->value])->whereNotNull('esd_tray_number')->pluck('esd_tray_number')->all();

        if ($requested !== null && $requested !== '') {
            return in_array($requested, $used, true) ? throw RepairException::because('esd_tray_in_use', ['tray' => $requested]) : $requested;
        }

        for ($number = 1; $number <= self::MAX_TRAYS; $number++) {
            $candidate = (string) $number;

            if (! in_array($candidate, $used, true)) {
                return $candidate;
            }
        }

        throw RepairException::because('no_free_tray');
    }

    private function assignLoaner(RepairTicket $ticket, string $loanerId, Carbon $now): void
    {
        $loaner = LoanerDevice::query()->whereKey($loanerId)->lockForUpdate()->first();

        if ($loaner === null || ! $loaner->isAvailable()) {
            throw RepairException::because('loaner_unavailable');
        }

        $loaner->forceFill(['current_ticket_id' => $ticket->id, 'assigned_at' => $now])->save();
        $ticket->forceFill(['loaner_device_id' => $loaner->id])->save();
    }
}
