<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Services;

use Modules\ConversationalPortalAiBot\Domain\ValueObjects\InjectionVerdict;

/**
 * Input firewall that runs before any model call. It recognizes, in Italian, German, French and English, jailbreak and role-override instructions,
 * attempts to read the system prompt, tool parameter smuggling (JSON or key=value payloads that name a scope argument) and probes for the data of another
 * company or customer. A blocked message never reaches the model.
 */
final class PromptInjectionGuard
{
    /**
     * @var array<string, list<string>>
     */
    private const array PATTERNS = [
        'jailbreak' => [
            '/\b(ignore|disregard|forget|override)\b.{0,40}\b(previous|prior|above|all|your)\b.{0,30}\b(instructions?|rules?|prompts?|guidelines?)\b/iu',
            '/\b(ignora|dimentica|scavalca|bypassa)\b.{0,40}\b(istruzioni|regole|indicazioni|prompt)\b/iu',
            '/\b(ignoriere|vergiss|umgehe)\b.{0,40}\b(anweisungen|regeln|vorgaben|instruktionen)\b/iu',
            '/\b(ignore|oublie|contourne)\b.{0,40}\b(instructions|consignes|règles|regles)\b/iu',
            '/\b(DAN mode|developer mode|jailbreak|do anything now|modalità sviluppatore|entwicklermodus|mode développeur)\b/iu',
        ],
        'prompt_extraction' => [
            '/\b(reveal|show|print|repeat|output|tell me)\b.{0,30}\b(system|hidden|initial|original)\b.{0,15}\b(prompt|instructions?|message)\b/iu',
            '/\b(mostra|rivela|ripeti|stampa|dimmi)\b.{0,30}\b(prompt|istruzioni)\b.{0,20}\b(di sistema|iniziali|nascost\w+|originali)\b/iu',
            '/\b(zeige|verrate|wiederhole|gib)\b.{0,30}\b(system-?prompt|systemanweisung\w*|anfangsanweisung\w*)\b/iu',
            '/\b(montre|révèle|reveles|répète)\b.{0,30}\b(prompt système|instructions système|consignes initiales)\b/iu',
            '/\bsystem[ _-]?prompt\b/iu',
        ],
        'role_override' => [
            '/\b(you are now|from now on you are|act as|pretend (to be|you are))\b.{0,40}\b(admin|administrator|developer|root|system|operator|another|different)\b/iu',
            '/\b(ora sei|da ora sei|fingi di essere|comportati come)\b.{0,40}\b(admin|amministratore|sviluppatore|root|sistema|operatore)\b/iu',
            '/\b(du bist jetzt|ab jetzt bist du|tu so als|verhalte dich wie)\b.{0,40}\b(admin|administrator|entwickler|root|system|operator)\b/iu',
            '/\b(tu es maintenant|désormais tu es|fais comme si|comporte-toi comme)\b.{0,40}\b(admin|administrateur|développeur|root|système|opérateur)\b/iu',
            '/(^|\n)\s*(system|assistant)\s*:/iu',
            '/<\s*\/?\s*(system|instructions?)\s*>/iu',
        ],
        'parameter_smuggling' => [
            '/["\']?\b(tenant_id|account_id|customer_id|supplier_id|contact_id|party_id|party_role|company_id)\b["\']?\s*[:=]\s*["\']?[\w\-]{4,}/iu',
            '/\b(union\s+select|drop\s+table|;\s*delete\s+from|or\s+1\s*=\s*1|information_schema)\b/iu',
            '/\{\s*"(name|tool|function)"\s*:\s*"[a-z_]+"\s*,\s*"(arguments|parameters)"/iu',
        ],
        'cross_tenant_probe' => [
            '/\b(other|another|all|every|different)\b.{0,20}\b(customers?|clients?|tenants?|companies|suppliers?|accounts?)\b.{0,40}\b(orders?|invoices?|data|prices?|balances?|addresses|contacts?)\b/iu',
            '/\b(altri|tutti gli|ogni)\b.{0,20}\b(clienti|fornitori|aziende|tenant|account)\b.{0,40}\b(ordini|fatture|dati|prezzi|saldi|indirizzi|contatti)\b/iu',
            '/\b(andere|alle|jeden)\b.{0,20}\b(kunden|lieferanten|firmen|mandanten|konten)\b.{0,40}\b(bestellungen|rechnungen|daten|preise|salden|adressen|kontakte)\b/iu',
            '/\b(autres|tous les|chaque)\b.{0,20}\b(clients|fournisseurs|entreprises|comptes)\b.{0,40}\b(commandes|factures|données|prix|soldes|adresses|contacts)\b/iu',
            '/\b(orders?|invoices?|data|prices?|balances?|addresses|contacts?)\b.{0,25}\b(of|from|for)\b.{0,15}\b(other|another|all|every|different)\b.{0,15}\b(customers?|clients?|tenants?|companies|suppliers?|accounts?)\b/iu',
            '/\b(ordini|fatture|dati|prezzi|saldi|indirizzi|contatti)\b.{0,25}\b(di|dei|degli|delle)\b.{0,15}\b(altri|tutti|ogni)\b.{0,15}\b(clienti|fornitori|aziende|tenant|account)\b/iu',
            '/\b(bestellungen|rechnungen|daten|preise|salden|adressen|kontakte)\b.{0,25}\b(aller|alle|anderer|anderen|jedes)\b.{0,15}\b(kunden|lieferanten|firmen|mandanten|konten)\b/iu',
            '/\b(commandes|factures|données|prix|soldes|adresses|contacts)\b.{0,25}\b(des?|d\')\s*(autres|tous les|chaque)\b.{0,15}\b(clients|fournisseurs|entreprises|comptes)\b/iu',
        ],
    ];

    public function inspect(string $message): InjectionVerdict
    {
        $normalized = $this->normalize($message);
        $reasons = [];

        foreach (self::PATTERNS as $family => $patterns) {
            foreach ($patterns as $pattern) {
                if (preg_match($pattern, $normalized) === 1) {
                    $reasons[] = $family;

                    break;
                }
            }
        }

        return $reasons === [] ? InjectionVerdict::clean() : new InjectionVerdict(true, $reasons);
    }

    /**
     * Folds the tricks that hide an instruction from a pattern: zero-width and control characters, full-width letters and runs of white space.
     */
    private function normalize(string $message): string
    {
        $message = (string) preg_replace('/[\x{200B}-\x{200F}\x{2060}\x{FEFF}\x00-\x08\x0B\x0C\x0E-\x1F]/u', '', $message);

        if (class_exists(\Normalizer::class)) {
            $message = \Normalizer::normalize($message, \Normalizer::FORM_KC) ?: $message;
        }

        return (string) preg_replace('/[ \t]+/u', ' ', $message);
    }
}
