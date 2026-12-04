<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the tenant security configurator (Mod 114, #360): the security posture score, the conditional access and
 * second factor settings added to the security policy, the second factor compliance report with the administrator reset,
 * the guided enrolment wizard (passkey or authenticator app, recovery codes) and the sign-in messages of the conditional
 * access and method restrictions. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text
 * de-CH and the French text fr-CH. Placeholders are written {name}. Keys live under `security.posture.*`,
 * `security.configurator.*`, `security.report.*`, `security.enroll.*` and `security.login.*`.
 */
final class TenantSecurityConfiguratorFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            // Security posture score
            'security.posture.tab' => ['Punteggio di sicurezza', 'Security score', 'Sicherheitsbewertung', 'Score de sécurité'],
            'security.posture.title' => ['Punteggio di sicurezza del tenant', 'Tenant security score', 'Sicherheitsbewertung des Mandanten', 'Score de sécurité du tenant'],
            'security.posture.refresh' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
            'security.posture.grade' => ['Livello {grade}', 'Grade {grade}', 'Stufe {grade}', 'Niveau {grade}'],
            'security.posture.adoption' => ['{enrolled} utenti su {total} ({percent}%) usano un secondo fattore', '{enrolled} of {total} users ({percent}%) use a second factor', '{enrolled} von {total} Benutzern ({percent} %) verwenden einen zweiten Faktor', '{enrolled} utilisateurs sur {total} ({percent} %) utilisent un second facteur'],
            'security.posture.categories' => ['Dettaglio per area', 'Breakdown by area', 'Aufschlüsselung nach Bereich', 'Détail par domaine'],
            'security.posture.recommendations' => ['Raccomandazioni', 'Recommendations', 'Empfehlungen', 'Recommandations'],
            'security.posture.none' => ['Nessuna raccomandazione: la configurazione è al massimo livello.', 'No recommendations: the configuration is at its best.', 'Keine Empfehlungen: Die Konfiguration ist auf dem höchsten Stand.', 'Aucune recommandation : la configuration est optimale.'],
            'security.posture.points' => ['+{points} punti', '+{points} points', '+{points} Punkte', '+{points} points'],
            'security.posture.load_failed' => ['Impossibile calcolare il punteggio di sicurezza.', 'The security score could not be calculated.', 'Die Sicherheitsbewertung konnte nicht berechnet werden.', 'Le score de sécurité n’a pas pu être calculé.'],
            'security.posture.severity.high' => ['Alta', 'High', 'Hoch', 'Élevée'],
            'security.posture.severity.medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'security.posture.severity.low' => ['Bassa', 'Low', 'Niedrig', 'Faible'],
            'security.posture.category.password_strength' => ['Robustezza delle password', 'Password strength', 'Passwortstärke', 'Robustesse des mots de passe'],
            'security.posture.category.breached_passwords' => ['Controllo password compromesse', 'Breached password check', 'Prüfung kompromittierter Passwörter', 'Contrôle des mots de passe compromis'],
            'security.posture.category.mfa_enforcement' => ['Obbligo del secondo fattore', 'Second factor enforcement', 'Pflicht zum zweiten Faktor', 'Obligation du second facteur'],
            'security.posture.category.mfa_adoption' => ['Adozione del secondo fattore', 'Second factor adoption', 'Nutzung des zweiten Faktors', 'Adoption du second facteur'],
            'security.posture.category.phishing_resistant' => ['Passkey resistenti al phishing', 'Phishing-resistant passkeys', 'Phishing-resistente Passkeys', 'Passkeys résistantes au phishing'],
            'security.posture.category.conditional_access' => ['Accesso condizionale (IP e Paese)', 'Conditional access (IP and country)', 'Bedingter Zugriff (IP und Land)', 'Accès conditionnel (IP et pays)'],
            'security.posture.category.session_controls' => ['Sessioni e blocco account', 'Sessions and account lockout', 'Sitzungen und Kontosperre', 'Sessions et verrouillage du compte'],
            'security.posture.recommendation.password_strength' => ['Richiedi almeno 12 caratteri, maiuscole, numeri, simboli e ricorda le ultime 5 password.', 'Require at least 12 characters, mixed case, digits and symbols, and remember the last 5 passwords.', 'Verlangen Sie mindestens 12 Zeichen, Gross-/Kleinschreibung, Ziffern und Symbole und merken Sie sich die letzten 5 Passwörter.', 'Exigez au moins 12 caractères, majuscules, chiffres et symboles, et mémorisez les 5 derniers mots de passe.'],
            'security.posture.recommendation.breached_passwords' => ['Attiva il controllo delle password compromesse (Have I Been Pwned, senza trasmettere la password).', 'Turn on the breached password check (Have I Been Pwned, the password is never sent).', 'Aktivieren Sie die Prüfung kompromittierter Passwörter (Have I Been Pwned, das Passwort wird nie übertragen).', 'Activez le contrôle des mots de passe compromis (Have I Been Pwned, le mot de passe n’est jamais transmis).'],
            'security.posture.recommendation.mfa_enforcement' => ['Rendi obbligatorio il secondo fattore per tutti gli utenti, o almeno per amministratori e area finanza.', 'Make the second factor mandatory for all users, or at least for administrators and finance.', 'Machen Sie den zweiten Faktor für alle Benutzer verpflichtend, mindestens aber für Administratoren und Finanzen.', 'Rendez le second facteur obligatoire pour tous les utilisateurs, ou au moins pour les administrateurs et la finance.'],
            'security.posture.recommendation.mfa_adoption' => ['Sollecita gli utenti senza secondo fattore: consulta il rapporto di conformità.', 'Follow up with users who have no second factor: see the compliance report.', 'Fordern Sie Benutzer ohne zweiten Faktor auf: siehe Konformitätsbericht.', 'Relancez les utilisateurs sans second facteur : consultez le rapport de conformité.'],
            'security.posture.recommendation.phishing_resistant' => ['Consenti e promuovi le passkey (Face ID, Touch ID, Windows Hello, chiavi di sicurezza): resistono al phishing.', 'Allow and promote passkeys (Face ID, Touch ID, Windows Hello, security keys): they resist phishing.', 'Erlauben und fördern Sie Passkeys (Face ID, Touch ID, Windows Hello, Sicherheitsschlüssel): Sie sind phishing-resistent.', 'Autorisez et encouragez les passkeys (Face ID, Touch ID, Windows Hello, clés de sécurité) : elles résistent au phishing.'],
            'security.posture.recommendation.conditional_access' => ['Limita l’accesso a Paesi e reti aziendali (per esempio solo CH e IT, o la VPN aziendale).', 'Restrict access to countries and company networks (for example only CH and IT, or the company VPN).', 'Beschränken Sie den Zugriff auf Länder und Firmennetzwerke (zum Beispiel nur CH und IT oder das Firmen-VPN).', 'Limitez l’accès à des pays et à des réseaux d’entreprise (par exemple seulement CH et IT, ou le VPN de l’entreprise).'],
            'security.posture.recommendation.session_controls' => ['Imposta inattività massima (60 minuti), durata massima della sessione (24 ore) e blocco dopo tentativi errati.', 'Set an idle timeout (60 minutes), an absolute session lifetime (24 hours) and a lockout after failed attempts.', 'Legen Sie eine Inaktivitätsgrenze (60 Minuten), eine maximale Sitzungsdauer (24 Stunden) und eine Sperre nach Fehlversuchen fest.', 'Définissez une inactivité maximale (60 minutes), une durée maximale de session (24 heures) et un verrouillage après les échecs.'],

            // Policy form additions
            'security.configurator.mode.none' => ['Facoltativo', 'Optional', 'Optional', 'Facultatif'],
            'security.configurator.mode.roles' => ['Obbligatorio per amministratori e area finanza (ruoli)', 'Mandatory for administrators and finance (roles)', 'Verpflichtend für Administratoren und Finanzen (Rollen)', 'Obligatoire pour les administrateurs et la finance (rôles)'],
            'security.configurator.mode.all' => ['Obbligatorio per tutti gli utenti', 'Mandatory for all users', 'Verpflichtend für alle Benutzer', 'Obligatoire pour tous les utilisateurs'],
            'security.configurator.preset_admin_finance' => ['Usa i ruoli amministratore e finanza', 'Use the administrator and finance roles', 'Rollen Administrator und Finanzen verwenden', 'Utiliser les rôles administrateur et finance'],
            'security.configurator.allowed_methods' => ['Metodi consentiti', 'Allowed methods', 'Erlaubte Methoden', 'Méthodes autorisées'],
            'security.configurator.allowed_methods_hint' => ['Gli utenti possono usare solo i metodi selezionati. I codici di recupero sono sempre accettati.', 'Users can use only the selected methods. Recovery codes are always accepted.', 'Benutzer können nur die ausgewählten Methoden verwenden. Wiederherstellungscodes werden immer akzeptiert.', 'Les utilisateurs ne peuvent utiliser que les méthodes sélectionnées. Les codes de récupération sont toujours acceptés.'],
            'security.configurator.method.totp' => ['App di autenticazione (TOTP)', 'Authenticator app (TOTP)', 'Authenticator-App (TOTP)', 'Application d’authentification (TOTP)'],
            'security.configurator.method.webauthn' => ['Passkey e chiavi di sicurezza (WebAuthn)', 'Passkeys and security keys (WebAuthn)', 'Passkeys und Sicherheitsschlüssel (WebAuthn)', 'Passkeys et clés de sécurité (WebAuthn)'],
            'security.configurator.method.email' => ['Codice via email', 'Email code', 'E-Mail-Code', 'Code par e-mail'],
            'security.configurator.method.sms' => ['Codice via SMS', 'SMS code', 'SMS-Code', 'Code par SMS'],
            'security.configurator.method.push' => ['Approvazione push su app mobile', 'Push approval in the mobile app', 'Push-Freigabe in der mobilen App', 'Approbation push dans l’application mobile'],
            'security.configurator.grace_hours' => ['Periodo di tolleranza per i nuovi utenti (ore)', 'Grace period for new users (hours)', 'Karenzzeit für neue Benutzer (Stunden)', 'Délai de grâce pour les nouveaux utilisateurs (heures)'],
            'security.configurator.grace_hours_hint' => ['Dopo l’ingresso nell’organizzazione l’utente può completare l’attivazione del secondo fattore entro questo tempo. 0 = subito obbligatorio.', 'After joining the organisation, the user can finish the second factor setup within this time. 0 = required at once.', 'Nach dem Beitritt zur Organisation kann der Benutzer die Einrichtung des zweiten Faktors innerhalb dieser Zeit abschliessen. 0 = sofort verpflichtend.', 'Après avoir rejoint l’organisation, l’utilisateur peut terminer la configuration du second facteur dans ce délai. 0 = obligatoire immédiatement.'],
            'security.configurator.absolute_timeout' => ['Durata massima della sessione (ore)', 'Maximum session lifetime (hours)', 'Maximale Sitzungsdauer (Stunden)', 'Durée maximale de la session (heures)'],
            'security.configurator.absolute_timeout_hint' => ['La sessione termina dopo questo tempo anche se l’utente è attivo. Vuoto = nessun limite.', 'The session ends after this time even if the user is active. Empty = no limit.', 'Die Sitzung endet nach dieser Zeit auch bei aktiven Benutzern. Leer = keine Begrenzung.', 'La session se termine après ce délai même si l’utilisateur est actif. Vide = aucune limite.'],
            'security.configurator.conditional_access' => ['Accesso condizionale (Paese e rete)', 'Conditional access (country and network)', 'Bedingter Zugriff (Land und Netzwerk)', 'Accès conditionnel (pays et réseau)'],
            'security.configurator.conditional_access_help' => ['Consenti l’accesso solo da Paesi e indirizzi autorizzati. Un elenco vuoto non pone limiti. Il salvataggio è rifiutato se bloccherebbe il tuo stesso accesso.', 'Allow access only from approved countries and addresses. An empty list sets no limit. Saving is refused if it would lock you out.', 'Erlauben Sie den Zugriff nur aus freigegebenen Ländern und Adressen. Eine leere Liste setzt keine Grenze. Das Speichern wird verweigert, wenn es Sie selbst aussperren würde.', 'Autorisez l’accès uniquement depuis des pays et des adresses approuvés. Une liste vide ne pose aucune limite. L’enregistrement est refusé s’il vous bloquait.'],
            'security.configurator.countries' => ['Paesi consentiti', 'Allowed countries', 'Erlaubte Länder', 'Pays autorisés'],
            'security.configurator.countries_hint' => ['Svizzera (CH) e Italia (IT) sono in cima all’elenco. Il Paese è quello indicato dalla rete perimetrale.', 'Switzerland (CH) and Italy (IT) are at the top of the list. The country is the one reported by the network edge.', 'Die Schweiz (CH) und Italien (IT) stehen oben in der Liste. Das Land ist das vom Netzwerkrand gemeldete.', 'La Suisse (CH) et l’Italie (IT) figurent en tête de liste. Le pays est celui signalé par le réseau périphérique.'],
            'security.configurator.ips' => ['Indirizzi IP e reti consentiti (CIDR)', 'Allowed IP addresses and networks (CIDR)', 'Erlaubte IP-Adressen und Netzwerke (CIDR)', 'Adresses IP et réseaux autorisés (CIDR)'],
            'security.configurator.ips_hint' => ['Per esempio 203.0.113.0/24 o 2001:db8::/32. Premi Invio dopo ogni voce.', 'For example 203.0.113.0/24 or 2001:db8::/32. Press Enter after each entry.', 'Zum Beispiel 203.0.113.0/24 oder 2001:db8::/32. Drücken Sie nach jedem Eintrag die Eingabetaste.', 'Par exemple 203.0.113.0/24 ou 2001:db8::/32. Appuyez sur Entrée après chaque entrée.'],
            'security.configurator.ips_invalid' => ['Indirizzo o rete non valida: {values}', 'Invalid address or network: {values}', 'Ungültige Adresse oder ungültiges Netzwerk: {values}', 'Adresse ou réseau non valide : {values}'],

            // Second factor compliance report
            'security.report.tab' => ['Conformità secondo fattore', 'Second factor compliance', 'Konformität zweiter Faktor', 'Conformité du second facteur'],
            'security.report.title' => ['Utenti senza secondo fattore', 'Users without a second factor', 'Benutzer ohne zweiten Faktor', 'Utilisateurs sans second facteur'],
            'security.report.help' => ['Stato di conformità dei membri rispetto alla policy: ruolo, metodi attivi, periodo di tolleranza residuo e ultimo accesso.', 'Compliance of the members with the policy: role, active methods, remaining grace period and last sign-in.', 'Konformität der Mitglieder mit der Richtlinie: Rolle, aktive Methoden, verbleibende Karenzzeit und letzte Anmeldung.', 'Conformité des membres à la politique : rôle, méthodes actives, délai de grâce restant et dernière connexion.'],
            'security.report.filter_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'security.report.search' => ['Cerca nome o email', 'Search name or email', 'Name oder E-Mail suchen', 'Rechercher nom ou e-mail'],
            'security.report.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'security.report.col_member' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'security.report.col_role' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'security.report.col_methods' => ['Metodi', 'Methods', 'Methoden', 'Méthodes'],
            'security.report.col_status' => ['Conformità', 'Compliance', 'Konformität', 'Conformité'],
            'security.report.col_last_login' => ['Ultimo accesso', 'Last sign-in', 'Letzte Anmeldung', 'Dernière connexion'],
            'security.report.status.compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'security.report.status.grace' => ['In tolleranza', 'In grace period', 'In Karenzzeit', 'En délai de grâce'],
            'security.report.status.non_compliant' => ['Non conforme', 'Non-compliant', 'Nicht konform', 'Non conforme'],
            'security.report.status.not_required' => ['Non richiesto', 'Not required', 'Nicht erforderlich', 'Non requis'],
            'security.report.method.totp' => ['App', 'App', 'App', 'Application'],
            'security.report.method.email' => ['Email', 'Email', 'E-Mail', 'E-mail'],
            'security.report.method.sms' => ['SMS', 'SMS', 'SMS', 'SMS'],
            'security.report.method.webauthn' => ['Passkey', 'Passkey', 'Passkey', 'Passkey'],
            'security.report.method.push' => ['Push', 'Push', 'Push', 'Push'],
            'security.report.grace_left' => ['Restano {days} g {hours} h', '{days} d {hours} h left', 'Noch {days} T {hours} Std.', 'Reste {days} j {hours} h'],
            'security.report.reset' => ['Reimposta secondo fattore', 'Reset second factor', 'Zweiten Faktor zurücksetzen', 'Réinitialiser le second facteur'],
            'security.report.reset_title' => ['Reimpostare il secondo fattore di {name}?', 'Reset the second factor of {name}?', 'Den zweiten Faktor von {name} zurücksetzen?', 'Réinitialiser le second facteur de {name} ?'],
            'security.report.reset_body' => ['Verranno rimossi tutti i metodi e i codici di recupero e chiuse le sessioni aperte. L’utente dovrà attivare di nuovo il secondo fattore. L’operazione è registrata nel registro di audit.', 'All methods and recovery codes are removed and open sessions are closed. The user must enrol a second factor again. The action is recorded in the audit log.', 'Alle Methoden und Wiederherstellungscodes werden entfernt und offene Sitzungen beendet. Der Benutzer muss den zweiten Faktor erneut einrichten. Die Aktion wird im Audit-Protokoll erfasst.', 'Toutes les méthodes et tous les codes de récupération sont supprimés et les sessions ouvertes fermées. L’utilisateur devra configurer à nouveau un second facteur. L’action est enregistrée dans le journal d’audit.'],
            'security.report.reset_done' => ['Secondo fattore di {name} reimpostato.', 'The second factor of {name} was reset.', 'Der zweite Faktor von {name} wurde zurückgesetzt.', 'Le second facteur de {name} a été réinitialisé.'],
            'security.report.reset_failed' => ['Impossibile reimpostare il secondo fattore.', 'The second factor could not be reset.', 'Der zweite Faktor konnte nicht zurückgesetzt werden.', 'Le second facteur n’a pas pu être réinitialisé.'],
            'security.report.load_failed' => ['Impossibile caricare il rapporto di conformità.', 'The compliance report could not be loaded.', 'Der Konformitätsbericht konnte nicht geladen werden.', 'Le rapport de conformité n’a pas pu être chargé.'],

            // Enrolment wizard
            'security.enroll.guided' => ['Configurazione guidata (passkey o app)', 'Guided setup (passkey or app)', 'Geführte Einrichtung (Passkey oder App)', 'Configuration guidée (passkey ou application)'],
            'security.enroll.step_method' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'security.enroll.step_setup' => ['Attivazione', 'Setup', 'Einrichtung', 'Activation'],
            'security.enroll.step_codes' => ['Codici di recupero', 'Recovery codes', 'Wiederherstellungscodes', 'Codes de récupération'],
            'security.enroll.method_passkey' => ['Passkey (Face ID, Touch ID, Windows Hello, chiave di sicurezza)', 'Passkey (Face ID, Touch ID, Windows Hello, security key)', 'Passkey (Face ID, Touch ID, Windows Hello, Sicherheitsschlüssel)', 'Passkey (Face ID, Touch ID, Windows Hello, clé de sécurité)'],
            'security.enroll.method_passkey_help' => ['Consigliato: il più sicuro e il più veloce, resiste al phishing.', 'Recommended: the safest and fastest, it resists phishing.', 'Empfohlen: am sichersten und schnellsten, phishing-resistent.', 'Recommandé : le plus sûr et le plus rapide, résistant au phishing.'],
            'security.enroll.method_totp' => ['App di autenticazione (codice QR)', 'Authenticator app (QR code)', 'Authenticator-App (QR-Code)', 'Application d’authentification (code QR)'],
            'security.enroll.method_totp_help' => ['Google Authenticator, Microsoft Authenticator, Proton Pass e simili.', 'Google Authenticator, Microsoft Authenticator, Proton Pass and similar apps.', 'Google Authenticator, Microsoft Authenticator, Proton Pass und ähnliche Apps.', 'Google Authenticator, Microsoft Authenticator, Proton Pass et applications similaires.'],
            'security.enroll.skip' => ['Lo farò più tardi', 'I will do it later', 'Später durchführen', 'Je le ferai plus tard'],
            'security.enroll.passkey_help' => ['Dai un nome a questo dispositivo, poi conferma con il tuo volto, la tua impronta, il PIN o la chiave di sicurezza quando il browser lo chiede.', 'Name this device, then confirm with your face, fingerprint, PIN or security key when the browser asks.', 'Geben Sie diesem Gerät einen Namen und bestätigen Sie dann mit Gesicht, Fingerabdruck, PIN oder Sicherheitsschlüssel, wenn der Browser fragt.', 'Donnez un nom à cet appareil, puis confirmez avec votre visage, votre empreinte, votre code PIN ou votre clé de sécurité lorsque le navigateur le demande.'],
            'security.enroll.device_name' => ['Nome del dispositivo', 'Device name', 'Gerätename', 'Nom de l’appareil'],
            'security.enroll.attachment_platform' => ['Biometria del dispositivo', 'Device biometrics', 'Biometrie des Geräts', 'Biométrie de l’appareil'],
            'security.enroll.attachment_cross_platform' => ['Chiave di sicurezza (YubiKey)', 'Security key (YubiKey)', 'Sicherheitsschlüssel (YubiKey)', 'Clé de sécurité (YubiKey)'],
            'security.enroll.passkey_waiting' => ['In attesa della conferma del dispositivo…', 'Waiting for the device confirmation…', 'Warten auf die Bestätigung des Geräts …', 'En attente de la confirmation de l’appareil…'],
            'security.enroll.passkey_register' => ['Registra la passkey', 'Register the passkey', 'Passkey registrieren', 'Enregistrer la passkey'],
            'security.enroll.passkey_cancelled' => ['La registrazione è stata annullata. Riprova.', 'The registration was cancelled. Try again.', 'Die Registrierung wurde abgebrochen. Versuchen Sie es erneut.', 'L’enregistrement a été annulé. Réessayez.'],
            'security.enroll.failed' => ['Impossibile completare l’attivazione. Riprova.', 'The setup could not be completed. Try again.', 'Die Einrichtung konnte nicht abgeschlossen werden. Versuchen Sie es erneut.', 'La configuration n’a pas pu être terminée. Réessayez.'],
            'security.enroll.totp_password_help' => ['Per sicurezza conferma la tua password prima di collegare l’app.', 'For safety, confirm your password before linking the app.', 'Bestätigen Sie zur Sicherheit Ihr Passwort, bevor Sie die App verbinden.', 'Par sécurité, confirmez votre mot de passe avant de lier l’application.'],
            'security.enroll.password' => ['Password attuale', 'Current password', 'Aktuelles Passwort', 'Mot de passe actuel'],
            'security.enroll.totp_start' => ['Genera il codice QR', 'Generate the QR code', 'QR-Code erzeugen', 'Générer le code QR'],
            'security.enroll.totp_scan' => ['Inquadra il codice QR con la tua app di autenticazione.', 'Scan the QR code with your authenticator app.', 'Scannen Sie den QR-Code mit Ihrer Authenticator-App.', 'Scannez le code QR avec votre application d’authentification.'],
            'security.enroll.totp_manual' => ['Non puoi inquadrarlo? Inserisci questa chiave a mano:', 'Cannot scan it? Enter this key by hand:', 'Scannen nicht möglich? Geben Sie diesen Schlüssel von Hand ein:', 'Impossible de le scanner ? Saisissez cette clé à la main :'],
            'security.enroll.totp_copy_secret' => ['Copia la chiave', 'Copy the key', 'Schlüssel kopieren', 'Copier la clé'],
            'security.enroll.totp_secret_copied' => ['Chiave copiata.', 'Key copied.', 'Schlüssel kopiert.', 'Clé copiée.'],
            'security.enroll.totp_code' => ['Codice a sei cifre dell’app', 'Six-digit code from the app', 'Sechsstelliger Code der App', 'Code à six chiffres de l’application'],
            'security.enroll.totp_confirm' => ['Verifica e attiva', 'Verify and enable', 'Prüfen und aktivieren', 'Vérifier et activer'],
            'security.enroll.back' => ['Cambia metodo', 'Change method', 'Methode wechseln', 'Changer de méthode'],
            'security.enroll.finish' => ['Ho finito', 'Finish', 'Fertig', 'Terminer'],
            'security.enroll.codes.warning' => ['Conserva questi codici di emergenza in un luogo sicuro: ognuno vale una sola volta e non verranno mostrati di nuovo.', 'Keep these emergency codes in a safe place: each works once and they will not be shown again.', 'Bewahren Sie diese Notfallcodes sicher auf: Jeder gilt nur einmal und sie werden nicht mehr angezeigt.', 'Conservez ces codes de secours en lieu sûr : chacun ne sert qu’une fois et ils ne seront plus affichés.'],
            'security.enroll.codes.download' => ['Scarica .txt', 'Download .txt', '.txt herunterladen', 'Télécharger .txt'],
            'security.enroll.codes.print' => ['Stampa', 'Print', 'Drucken', 'Imprimer'],
            'security.enroll.codes.acknowledge' => ['Ho salvato i codici di recupero in un luogo sicuro.', 'I have saved the recovery codes in a safe place.', 'Ich habe die Wiederherstellungscodes sicher gespeichert.', 'J’ai enregistré les codes de récupération en lieu sûr.'],
            'security.enroll.codes.file_title' => ['FatturaFacile: codici di recupero monouso', 'FatturaFacile: single-use recovery codes', 'FatturaFacile: Wiederherstellungscodes zur einmaligen Verwendung', 'FatturaFacile : codes de récupération à usage unique'],

            // Sign-in messages
            'security.login.conditional_access_ip' => ['Accesso non consentito da questo indirizzo IP.', 'Access is not allowed from this IP address.', 'Der Zugriff von dieser IP-Adresse ist nicht erlaubt.', 'L’accès n’est pas autorisé depuis cette adresse IP.'],
            'security.login.conditional_access_country' => ['Accesso non consentito da questo Paese.', 'Access is not allowed from this country.', 'Der Zugriff aus diesem Land ist nicht erlaubt.', 'L’accès n’est pas autorisé depuis ce pays.'],
            'security.login.conditional_access_denied' => ['Accesso non consentito da questa posizione. Contatta l’amministratore della tua organizzazione.', 'Access is not allowed from this location. Contact the administrator of your organisation.', 'Der Zugriff von diesem Standort ist nicht erlaubt. Wenden Sie sich an den Administrator Ihrer Organisation.', 'L’accès n’est pas autorisé depuis cet emplacement. Contactez l’administrateur de votre organisation.'],
            'security.login.method_not_allowed' => ['La tua organizzazione non consente questo metodo. Usa un altro metodo o un codice di recupero.', 'Your organisation does not allow this method. Use another method or a recovery code.', 'Ihre Organisation erlaubt diese Methode nicht. Verwenden Sie eine andere Methode oder einen Wiederherstellungscode.', 'Votre organisation n’autorise pas cette méthode. Utilisez une autre méthode ou un code de récupération.'],

            // Push approval and lock countdown (follow-up)
            'auth.mfa.method.push' => ['Approvazione sul telefono', 'Phone approval', 'Freigabe auf dem Telefon', 'Approbation sur le téléphone'],
            'security.login.locked_countdown' => ['Account bloccato. Potrai riprovare tra {time}.', 'Account locked. You can try again in {time}.', 'Konto gesperrt. Sie können es in {time} erneut versuchen.', 'Compte verrouillé. Vous pourrez réessayer dans {time}.'],
            'security.enroll.grace_title' => ['Attiva la verifica in due passaggi', 'Turn on two-step verification', 'Aktivieren Sie die Bestätigung in zwei Schritten', 'Activez la vérification en deux étapes'],
            'security.enroll.grace_body' => ['La tua organizzazione la richiede: puoi ancora completare la configurazione entro il periodo di tolleranza, poi l’accesso sarà limitato.', 'Your organization requires it: you can still finish the setup within the grace period, after which access will be limited.', 'Ihre Organisation verlangt sie: Sie können die Einrichtung noch innerhalb der Karenzzeit abschliessen, danach wird der Zugriff eingeschränkt.', 'Votre organisation l’exige : vous pouvez encore terminer la configuration pendant le délai de grâce, après quoi l’accès sera limité.'],
            'security.enroll.profile_title' => ['Configurazione guidata', 'Guided setup', 'Geführte Einrichtung', 'Configuration guidée'],
            'security.enroll.profile_body' => ['Proteggi il tuo account con una passkey o un’app di autenticazione, seguendo pochi passaggi.', 'Protect your account with a passkey or an authenticator app in a few steps.', 'Schützen Sie Ihr Konto in wenigen Schritten mit einem Passkey oder einer Authenticator-App.', 'Protégez votre compte avec une passkey ou une application d’authentification en quelques étapes.'],
            'security.enroll.profile_button' => ['Avvia la configurazione guidata', 'Start the guided setup', 'Geführte Einrichtung starten', 'Démarrer la configuration guidée'],
            'security.push.challenge_hint' => ['Apri l’app sul telefono e scegli il numero mostrato qui sotto per approvare l’accesso.', 'Open the app on your phone and choose the number shown below to approve the sign-in.', 'Öffnen Sie die App auf Ihrem Telefon und wählen Sie die unten angezeigte Zahl, um die Anmeldung zu genehmigen.', 'Ouvrez l’application sur votre téléphone et choisissez le numéro affiché ci-dessous pour approuver la connexion.'],
            'security.push.challenge_starting' => ['Invio della richiesta al telefono…', 'Sending the request to your phone…', 'Anfrage wird an Ihr Telefon gesendet …', 'Envoi de la demande à votre téléphone…'],
            'security.push.challenge_waiting' => ['In attesa dell’approvazione sul telefono…', 'Waiting for your approval on the phone…', 'Warten auf die Freigabe auf dem Telefon …', 'En attente de votre approbation sur le téléphone…'],
            'security.push.challenge_approved' => ['Approvato. Completo l’accesso…', 'Approved. Finishing the sign-in…', 'Genehmigt. Anmeldung wird abgeschlossen …', 'Approuvé. Finalisation de la connexion…'],
            'security.push.challenge_denied' => ['La richiesta è stata rifiutata sul telefono.', 'The request was denied on the phone.', 'Die Anfrage wurde auf dem Telefon abgelehnt.', 'La demande a été refusée sur le téléphone.'],
            'security.push.challenge_expired' => ['La richiesta è scaduta.', 'The request expired.', 'Die Anfrage ist abgelaufen.', 'La demande a expiré.'],
            'security.push.challenge_failed' => ['Impossibile completare la richiesta. Riprova o usa un altro metodo.', 'The request could not be completed. Try again or use another method.', 'Die Anfrage konnte nicht abgeschlossen werden. Versuchen Sie es erneut oder verwenden Sie eine andere Methode.', 'La demande n’a pas pu aboutir. Réessayez ou utilisez une autre méthode.'],
            'security.push.challenge_retry' => ['Invia di nuovo la richiesta', 'Send the request again', 'Anfrage erneut senden', 'Renvoyer la demande'],
            'security.push.title' => ['Approvazione push sul telefono', 'Phone push approval', 'Push-Freigabe auf dem Telefon', 'Approbation push sur le téléphone'],
            'security.push.description' => ['Approva gli accessi dal telefono scegliendo il numero mostrato sullo schermo di accesso. Serve un dispositivo mobile già registrato dall’app.', 'Approve sign-ins from your phone by choosing the number shown on the sign-in screen. It needs a mobile device already registered by the app.', 'Genehmigen Sie Anmeldungen auf dem Telefon, indem Sie die auf dem Anmeldebildschirm angezeigte Zahl wählen. Erforderlich ist ein bereits von der App registriertes Mobilgerät.', 'Approuvez les connexions depuis votre téléphone en choisissant le numéro affiché à l’écran de connexion. Il faut un appareil mobile déjà enregistré par l’application.'],
            'security.push.pick_device' => ['Scegli il dispositivo', 'Choose the device', 'Gerät auswählen', 'Choisissez l’appareil'],
            'security.push.no_devices' => ['Nessun dispositivo mobile registrato. Accedi dall’app mobile e riprova.', 'No registered mobile device. Sign in from the mobile app and try again.', 'Kein registriertes Mobilgerät. Melden Sie sich in der mobilen App an und versuchen Sie es erneut.', 'Aucun appareil mobile enregistré. Connectez-vous depuis l’application mobile et réessayez.'],
            'security.push.enable' => ['Attiva l’approvazione push', 'Enable push approval', 'Push-Freigabe aktivieren', 'Activer l’approbation push'],
            'security.push.disable' => ['Disattiva l’approvazione push', 'Disable push approval', 'Push-Freigabe deaktivieren', 'Désactiver l’approbation push'],
            'security.push.enabled_toast' => ['Approvazione push attivata.', 'Push approval enabled.', 'Push-Freigabe aktiviert.', 'Approbation push activée.'],
            'security.push.disabled_toast' => ['Approvazione push disattivata.', 'Push approval disabled.', 'Push-Freigabe deaktiviert.', 'Approbation push désactivée.'],
            'security.push.enable_failed' => ['Impossibile attivare l’approvazione push su questo dispositivo.', 'Push approval could not be enabled on this device.', 'Die Push-Freigabe konnte auf diesem Gerät nicht aktiviert werden.', 'L’approbation push n’a pas pu être activée sur cet appareil.'],
            'security.push.disable_failed' => ['Impossibile disattivare l’approvazione push.', 'Push approval could not be disabled.', 'Die Push-Freigabe konnte nicht deaktiviert werden.', 'L’approbation push n’a pas pu être désactivée.'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'de' => 2,
            'fr' => 3,
            default => 1,
        };

        return array_map(static fn (array $values): string => $values[$index], self::definitions());
    }
}
