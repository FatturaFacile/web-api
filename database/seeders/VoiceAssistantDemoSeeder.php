<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Hands-free voice assistants (Mod 121) for the first company of the installation, so the settings page and the audit viewer are populated in demo
 * environments: an in-app console link and a Siri Shortcuts link of its owner (without a Voice PIN: a PIN is a personal secret that each person sets
 * themselves) and a handful of executed commands. Idempotent: the links are keyed by user, platform and device, and the commands are written only while
 * the company has none. The texts of the interface and of the spoken answers are in the translation seeders.
 */
final class VoiceAssistantDemoSeeder extends Seeder
{
    /** @var list<array{0: string, 1: string, 2: string, 3: bool, 4: bool, 5: bool, 6: ?string, 7: string}> platform, intent, utterance, requires pin, pin verified, success, error code, spoken */
    private const array COMMANDS = [
        ['in_app_voice_webrtc', 'check_item_stock_availability', 'quanti pezzi di vite M8 abbiamo', false, false, true, null, 'Di vite M8 sono disponibili 1200 pezzi.'],
        ['in_app_voice_webrtc', 'start_job_order_timer', 'avvia il timer sulla commessa rossi', false, false, true, null, 'Timer avviato sulla commessa Rossi.'],
        ['in_app_voice_webrtc', 'stop_job_order_timer', 'ferma il timer', false, false, true, null, 'Timer fermato. Ho registrato 1 ora e 30 minuti.'],
        ['in_app_voice_webrtc', 'check_cash_liquidity', 'quanta liquidità abbiamo', true, false, false, 'pin_required', 'Per proseguire dimmi il tuo PIN vocale.'],
        ['in_app_voice_webrtc', 'check_cash_liquidity', 'il mio pin è 0000', true, true, true, null, 'La liquidità attuale è di CHF 48\'250.00.'],
        ['apple_siri_app_shortcuts', 'clock_in_out_attendance', 'timbra entrata', false, false, true, null, 'Buon lavoro. Ho registrato l\'entrata alle 08:02.'],
        ['apple_siri_app_shortcuts', 'create_crm_visit_note', 'nota di visita per Bianchi', false, false, false, 'customer_not_found', 'Non trovo nessun cliente o lead chiamato Bianchi.'],
    ];

    public function run(): void
    {
        $tenant = Tenant::query()->orderBy('created_at')->first();

        if (! $tenant instanceof Tenant) {
            return;
        }

        app(TenantContext::class)->runWithTenant($tenant, function () use ($tenant): void {
            $owner = $this->owner($tenant);

            if (! $owner instanceof User) {
                return;
            }

            $linkings = app(VoiceLinkingService::class);
            $locale = VoiceLocale::ItalianSwitzerland;
            $web = $linkings->link($owner, (string) $tenant->id, VoicePlatform::InAppVoiceWebRtc, $locale, ['device_fingerprint' => 'demo-browser', 'display_name' => 'Browser']);
            $siri = $linkings->link($owner, (string) $tenant->id, VoicePlatform::AppleSiriAppShortcuts, $locale, ['device_fingerprint' => 'demo-iphone', 'display_name' => 'iPhone']);

            $this->commands($tenant, $owner, ['in_app_voice_webrtc' => $web, 'apple_siri_app_shortcuts' => $siri]);
        });
    }

    private function owner(Tenant $tenant): ?User
    {
        $ownerId = DB::table('tenant_user')->where('tenant_id', $tenant->id)->where('role', 'owner')->value('user_id')
            ?? DB::table('tenant_user')->where('tenant_id', $tenant->id)->value('user_id');

        return $ownerId === null ? null : User::query()->find($ownerId);
    }

    /**
     * @param  array<string, VoiceAssistantAccountLinking>  $linkings
     */
    private function commands(Tenant $tenant, User $owner, array $linkings): void
    {
        if (DB::table('voice_command_execution_logs')->where('tenant_id', $tenant->id)->exists()) {
            return;
        }

        $rows = [];
        $at = now()->subDays(2);

        foreach (self::COMMANDS as $index => [$platform, $intent, $utterance, $requiresPin, $pinVerified, $success, $error, $spoken]) {
            $moment = $at->copy()->addMinutes($index * 7);
            $rows[] = [
                'id' => (string) Str::uuid7(),
                'tenant_id' => $tenant->id,
                'user_id' => $owner->id,
                'voice_assistant_account_linking_id' => $linkings[$platform]->id,
                'voice_platform' => $platform,
                'session_id' => 'demo-session-'.intdiv($index, 2),
                'correlation_id' => 'demo-'.($index + 1),
                'transcribed_utterance' => $utterance,
                'resolved_intent_name' => $intent,
                'slot_parameters_json' => '[]',
                'executed_command_or_query' => 'Demo::'.$intent,
                'spoken_response_text' => $spoken,
                'requires_pin_verification' => $requiresPin,
                'pin_verified' => $pinVerified,
                'success' => $success,
                'error_code' => $error,
                'execution_duration_ms' => 120 + $index * 35,
                'created_at' => $moment,
                'updated_at' => $moment,
            ];
        }

        DB::table('voice_command_execution_logs')->insert($rows);
    }
}
