<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Validation\ValidationException;
use Modules\Communication\DTOs\DeliveryMessage;
use Modules\Communication\Services\MessageDispatcher;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\ReminderChannel;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Models\CarePackage;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Follow-up reminders: when the next recommended visit of an active package is within its reminder window the patient receives one WhatsApp and/or
 * e-mail message through the communication module (the delivery is logged there). A visit date is reminded once; the message carries the date only,
 * never clinical content.
 */
final class ReminderService
{
    public function __construct(private readonly MessageDispatcher $dispatcher, private readonly NutritionDictionary $dictionary) {}

    /**
     * Reminds the packages of the active company that are due; returns how many packages were reminded.
     */
    public function sendDue(?CarbonImmutable $today = null): int
    {
        $today ??= CarbonImmutable::today();
        $reminded = 0;

        $candidates = CarePackage::query()
            ->where('status', PackageStatus::ACTIVE->value)
            ->whereNotNull('next_recommended_visit_date')
            ->whereDate('next_recommended_visit_date', '>=', $today->toDateString())
            ->get();

        foreach ($candidates as $package) {
            $visitDate = $package->next_recommended_visit_date;

            if ($visitDate === null || $visitDate->toDateString() === $package->last_reminder_visit_date?->toDateString()) {
                continue;
            }

            if ($visitDate->startOfDay()->subDays($package->reminder_days_before)->gt($today)) {
                continue;
            }

            if ($this->remind($package) > 0) {
                $reminded++;
            }
        }

        return $reminded;
    }

    /**
     * Sends the reminder of a package now (also the manual trigger of the practitioner); returns the number of messages that left.
     *
     * @throws NutritionException package_not_found, package_closed, no_reminder_recipient
     */
    public function remindNow(string $packageId): CarePackage
    {
        $package = CarePackage::query()->find($packageId) ?? throw NutritionException::because('package_not_found', [], 404);

        if ($package->status !== PackageStatus::ACTIVE || $package->next_recommended_visit_date === null) {
            throw NutritionException::because('package_closed');
        }

        if ($this->remind($package) === 0) {
            throw NutritionException::because('no_reminder_recipient');
        }

        return $package->refresh();
    }

    private function remind(CarePackage $package): int
    {
        $record = NutritionRecord::query()->with('customer')->find($package->nutrition_record_id);
        $contact = $record?->customer;

        if ($record === null || $contact === null || $package->next_recommended_visit_date === null) {
            return 0;
        }

        $locale = $this->dictionary->language((string) ($contact->document_language ?: app()->getLocale()));
        $date = $package->next_recommended_visit_date->format('d.m.Y');
        $subject = (string) __('nutrition_practice.reminder.subject', [], $locale);
        $body = (string) __('nutrition_practice.reminder.body', ['name' => (string) strtok($record->patient_name, ' '), 'date' => $date], $locale);

        $sent = 0;

        foreach ($this->channels($package->reminder_channel) as $channel) {
            $address = trim((string) ($channel === 'email' ? $contact->email : $contact->phone));

            if ($address === '') {
                continue;
            }

            try {
                $settings = $this->dispatcher->settings($channel);
            } catch (ValidationException) {
                continue;
            }

            $log = $this->dispatcher->dispatch($channel, new DeliveryMessage($channel, $address, $subject, $body), [
                'tenant_id' => (string) $package->tenant_id,
                'document_type' => 'nutrition_package',
                'document_id' => (string) $package->id,
                'message_type' => 'nutrition_followup_reminder',
                'locale' => $locale,
            ], $settings);

            if ($log->status !== 'failed') {
                $sent++;
            }
        }

        if ($sent > 0) {
            $package->update(['last_reminder_sent_at' => now(), 'last_reminder_visit_date' => $package->next_recommended_visit_date->toDateString()]);
        }

        return $sent;
    }

    /**
     * @return list<string>
     */
    private function channels(ReminderChannel $channel): array
    {
        return match ($channel) {
            ReminderChannel::WHATSAPP => ['whatsapp'],
            ReminderChannel::EMAIL => ['email'],
            ReminderChannel::BOTH => ['whatsapp', 'email'],
        };
    }
}
