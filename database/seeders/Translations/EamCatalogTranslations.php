<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * The catalogs of the industrial EAM module (Mod 149) in it / en / de / fr: the ISO 14224 taxonomy (equipment class, failure mode, failure mechanism and
 * failure cause; EAM.FC.<code>) and the safety checklist templates of SUVA / EKAS and D.Lgs. 81/08 (EAM.TPL.<code>.TITLE and EAM.TPL.<code>.S<n>). Each entry
 * is [it, en, de, fr]. The codes are the ones of the ISO 14224 tables; the texts are the working labels of the company, not the text of the standard.
 */
final class EamCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::equipmentClasses(), self::failureModes(), self::failureMechanisms(), self::failureCauses(), self::loto(), self::inspections());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function equipmentClasses(): array
    {
        return [
            'EAM.FC.EQ-MACHTOOL' => ['Macchina utensile (CNC, tornio, fresa)', 'Machine tool (CNC, lathe, mill)', 'Werkzeugmaschine (CNC, Drehmaschine, Fräse)', 'Machine-outil (CNC, tour, fraiseuse)'],
            'EAM.FC.EQ-PACKAGING' => ['Macchina confezionatrice / imballatrice', 'Packaging machine', 'Verpackungsmaschine', 'Machine d’emballage'],
            'EAM.FC.EQ-CONVEYOR' => ['Trasportatore / nastro', 'Conveyor', 'Förderer / Förderband', 'Convoyeur'],
            'EAM.FC.EQ-PUMP' => ['Pompa', 'Pump', 'Pumpe', 'Pompe'],
            'EAM.FC.EQ-COMPRESSOR' => ['Compressore', 'Compressor', 'Kompressor', 'Compresseur'],
            'EAM.FC.EQ-MOTOR' => ['Motore elettrico', 'Electric motor', 'Elektromotor', 'Moteur électrique'],
            'EAM.FC.EQ-HYDRAULIC' => ['Centrale idraulica', 'Hydraulic power unit', 'Hydraulikaggregat', 'Centrale hydraulique'],
            'EAM.FC.EQ-VESSEL' => ['Recipiente a pressione', 'Pressure vessel', 'Druckbehälter', 'Récipient sous pression'],
            'EAM.FC.EQ-VALVE' => ['Valvola', 'Valve', 'Ventil', 'Vanne'],
            'EAM.FC.EQ-CRANE' => ['Gru / apparecchio di sollevamento', 'Crane / lifting appliance', 'Kran / Hebezeug', 'Grue / appareil de levage'],
            'EAM.FC.EQ-FORKLIFT' => ['Carrello elevatore', 'Forklift truck', 'Gabelstapler', 'Chariot élévateur'],
            'EAM.FC.EQ-CONTROL' => ['Sistema di controllo (PLC, azionamenti)', 'Control system (PLC, drives)', 'Steuerungssystem (SPS, Antriebe)', 'Système de commande (API, variateurs)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function failureModes(): array
    {
        return [
            'EAM.FC.FM-BRD' => ['Guasto totale (breakdown)', 'Breakdown', 'Totalausfall', 'Panne totale'],
            'EAM.FC.FM-FTS' => ['Mancato avviamento a richiesta', 'Fail to start on demand', 'Start auf Anforderung fehlgeschlagen', 'Échec de démarrage sur demande'],
            'EAM.FC.FM-STP' => ['Mancato arresto a richiesta', 'Fail to stop on demand', 'Stopp auf Anforderung fehlgeschlagen', 'Échec d’arrêt sur demande'],
            'EAM.FC.FM-UST' => ['Arresto spurio', 'Spurious stop', 'Unbeabsichtigter Stopp', 'Arrêt intempestif'],
            'EAM.FC.FM-SPO' => ['Funzionamento spurio', 'Spurious operation', 'Unbeabsichtigter Betrieb', 'Fonctionnement intempestif'],
            'EAM.FC.FM-FTF' => ['Mancato funzionamento a richiesta', 'Fail to function on demand', 'Funktion auf Anforderung fehlgeschlagen', 'Défaut de fonction sur demande'],
            'EAM.FC.FM-LOO' => ['Prestazione insufficiente', 'Low output', 'Zu geringe Leistung', 'Rendement insuffisant'],
            'EAM.FC.FM-HIO' => ['Prestazione eccessiva', 'High output', 'Zu hohe Leistung', 'Rendement excessif'],
            'EAM.FC.FM-ERO' => ['Uscita irregolare / instabile', 'Erratic output', 'Unregelmäßige Ausgabe', 'Sortie erratique'],
            'EAM.FC.FM-AIR' => ['Lettura anomala dello strumento', 'Abnormal instrument reading', 'Abnormale Messwertanzeige', 'Lecture anormale de l’instrument'],
            'EAM.FC.FM-PDE' => ['Deviazione di parametro', 'Parameter deviation', 'Parameterabweichung', 'Dérive de paramètre'],
            'EAM.FC.FM-ELF' => ['Perdita esterna di fluido', 'External leakage of fluid', 'Äußere Leckage (Flüssigkeit)', 'Fuite externe de fluide'],
            'EAM.FC.FM-INL' => ['Perdita interna', 'Internal leakage', 'Innere Leckage', 'Fuite interne'],
            'EAM.FC.FM-PLU' => ['Intasamento / ostruzione', 'Plugged / choked', 'Verstopfung', 'Colmatage / obstruction'],
            'EAM.FC.FM-OHE' => ['Surriscaldamento', 'Overheating', 'Überhitzung', 'Surchauffe'],
            'EAM.FC.FM-VIB' => ['Vibrazioni', 'Vibration', 'Vibration', 'Vibrations'],
            'EAM.FC.FM-NOI' => ['Rumore anomalo', 'Abnormal noise', 'Auffällige Geräusche', 'Bruit anormal'],
            'EAM.FC.FM-STD' => ['Deficienza strutturale', 'Structural deficiency', 'Strukturelle Mängel', 'Défaillance structurelle'],
            'EAM.FC.FM-SER' => ['Problema minore in esercizio', 'Minor in-service problem', 'Geringfügige Betriebsstörung', 'Problème mineur en service'],
            'EAM.FC.FM-UNK' => ['Sconosciuto', 'Unknown', 'Unbekannt', 'Inconnu'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function failureMechanisms(): array
    {
        return [
            'EAM.FC.FMC-MECHANICAL' => ['Guasto meccanico', 'Mechanical failure', 'Mechanischer Ausfall', 'Défaillance mécanique'],
            'EAM.FC.FMC-LEAKAGE' => ['Trafilamento / perdita', 'Leakage', 'Leckage', 'Fuite'],
            'EAM.FC.FMC-VIBRATION' => ['Vibrazione meccanica', 'Mechanical vibration', 'Mechanische Vibration', 'Vibration mécanique'],
            'EAM.FC.FMC-MISALIGNMENT' => ['Disallineamento / gioco errato', 'Misalignment / clearance failure', 'Fehlausrichtung / Spielfehler', 'Désalignement / jeu incorrect'],
            'EAM.FC.FMC-LOOSENESS' => ['Allentamento', 'Looseness', 'Lockerung', 'Desserrage'],
            'EAM.FC.FMC-STICKING' => ['Grippaggio / bloccaggio', 'Sticking / seizure', 'Festsitzen / Klemmen', 'Grippage / blocage'],
            'EAM.FC.FMC-MATERIAL' => ['Guasto del materiale', 'Material failure', 'Materialversagen', 'Défaillance du matériau'],
            'EAM.FC.FMC-CORROSION' => ['Corrosione', 'Corrosion', 'Korrosion', 'Corrosion'],
            'EAM.FC.FMC-EROSION' => ['Erosione / cavitazione', 'Erosion / cavitation', 'Erosion / Kavitation', 'Érosion / cavitation'],
            'EAM.FC.FMC-WEAR' => ['Usura', 'Wear', 'Verschleiß', 'Usure'],
            'EAM.FC.FMC-FATIGUE' => ['Fatica / rottura', 'Fatigue / breakage', 'Ermüdung / Bruch', 'Fatigue / rupture'],
            'EAM.FC.FMC-OVERHEATING' => ['Surriscaldamento del materiale', 'Material overheating', 'Materialüberhitzung', 'Surchauffe du matériau'],
            'EAM.FC.FMC-INSTRUMENTATION' => ['Guasto di strumentazione e controllo', 'Instrumentation and control failure', 'Mess- und Regelungsausfall', 'Défaillance d’instrumentation et de commande'],
            'EAM.FC.FMC-CONTROL' => ['Guasto del controllo', 'Control failure', 'Steuerungsausfall', 'Défaillance de la commande'],
            'EAM.FC.FMC-NOSIGNAL' => ['Nessun segnale / allarme', 'No signal / indication / alarm', 'Kein Signal / keine Anzeige / kein Alarm', 'Pas de signal / indication / alarme'],
            'EAM.FC.FMC-FAULTYSIGNAL' => ['Segnale errato', 'Faulty signal', 'Fehlerhaftes Signal', 'Signal erroné'],
            'EAM.FC.FMC-SOFTWARE' => ['Guasto software', 'Software failure', 'Softwarefehler', 'Défaillance logicielle'],
            'EAM.FC.FMC-ELECTRICAL' => ['Guasto elettrico', 'Electrical failure', 'Elektrischer Ausfall', 'Défaillance électrique'],
            'EAM.FC.FMC-SHORTCIRCUIT' => ['Cortocircuito', 'Short circuit', 'Kurzschluss', 'Court-circuit'],
            'EAM.FC.FMC-OPENCIRCUIT' => ['Circuito aperto', 'Open circuit', 'Offener Stromkreis', 'Circuit ouvert'],
            'EAM.FC.FMC-NOPOWER' => ['Mancanza di alimentazione', 'No power / voltage', 'Keine Spannung', 'Absence d’alimentation'],
            'EAM.FC.FMC-EARTHFAULT' => ['Guasto di terra / isolamento', 'Earth / insulation fault', 'Erd- / Isolationsfehler', 'Défaut de terre / d’isolement'],
            'EAM.FC.FMC-EXTERNAL' => ['Influenza esterna', 'External influence', 'Äußere Einwirkung', 'Influence externe'],
            'EAM.FC.FMC-BLOCKAGE' => ['Blocco / intasamento', 'Blockage / plugging', 'Blockade / Verstopfung', 'Blocage / colmatage'],
            'EAM.FC.FMC-CONTAMINATION' => ['Contaminazione', 'Contamination', 'Verunreinigung', 'Contamination'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function failureCauses(): array
    {
        return [
            'EAM.FC.FCS-DESIGN' => ['Causa di progetto', 'Design related', 'Konstruktionsbedingt', 'Lié à la conception'],
            'EAM.FC.FCS-MANUFACTURING' => ['Difetto di fabbricazione', 'Manufacturing defect', 'Herstellungsfehler', 'Défaut de fabrication'],
            'EAM.FC.FCS-INSTALLATION' => ['Errore di installazione', 'Installation error', 'Installationsfehler', 'Erreur d’installation'],
            'EAM.FC.FCS-AGEING' => ['Invecchiamento / usura normale', 'Ageing / expected wear', 'Alterung / normaler Verschleiß', 'Vieillissement / usure normale'],
            'EAM.FC.FCS-OPERATION' => ['Errore di conduzione', 'Operating error', 'Bedienfehler', 'Erreur de conduite'],
            'EAM.FC.FCS-OVERLOAD' => ['Sovraccarico / uso improprio', 'Overload / improper use', 'Überlastung / unsachgemäße Verwendung', 'Surcharge / usage inapproprié'],
            'EAM.FC.FCS-MAINTENANCE' => ['Manutenzione inadeguata', 'Inadequate maintenance', 'Mangelhafte Instandhaltung', 'Maintenance inadéquate'],
            'EAM.FC.FCS-LUBRICATION' => ['Lubrificazione errata o mancante', 'Incorrect or missing lubrication', 'Falsche oder fehlende Schmierung', 'Lubrification incorrecte ou absente'],
            'EAM.FC.FCS-MANAGEMENT' => ['Causa organizzativa', 'Management related', 'Organisationsbedingt', 'Lié à l’organisation'],
            'EAM.FC.FCS-EXTERNAL' => ['Causa esterna (rete, ambiente)', 'External cause (supply, environment)', 'Äußere Ursache (Netz, Umgebung)', 'Cause externe (réseau, environnement)'],
            'EAM.FC.FCS-UNKNOWN' => ['Causa sconosciuta', 'Unknown cause', 'Unbekannte Ursache', 'Cause inconnue'],
        ];
    }

    /**
     * SUVA / EKAS "stop to danger" lockout / tagout checklist (Switzerland).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function loto(): array
    {
        return [
            'EAM.TPL.LOTO_CH_SUVA.TITLE' => ['SUVA / EKAS: Stop al pericolo — blocco e segnalazione (LOTO)', 'SUVA / EKAS: Stop to danger — lockout and tagout (LOTO)', 'SUVA / EKAS: Stopp bei Gefahr — Sperren und Kennzeichnen (LOTO)', 'SUVA / CFST : Stop au danger — consignation et étiquetage (LOTO)'],
            'EAM.TPL.LOTO_CH_SUVA.S1' => ['Definire l’intervento: macchina, fonti di energia e persone coinvolte; informare gli operatori del reparto.', 'Define the job: machine, energy sources and people involved; inform the operators of the department.', 'Arbeit festlegen: Maschine, Energiequellen und beteiligte Personen; Mitarbeitende der Abteilung informieren.', 'Définir l’intervention : machine, sources d’énergie et personnes concernées ; informer les opérateurs du secteur.'],
            'EAM.TPL.LOTO_CH_SUVA.S2' => ['Arrestare la macchina con la procedura normale e portarla in condizione sicura.', 'Stop the machine with the normal procedure and bring it to a safe state.', 'Maschine im Normalbetrieb stoppen und in einen sicheren Zustand bringen.', 'Arrêter la machine selon la procédure normale et la mettre en état sûr.'],
            'EAM.TPL.LOTO_CH_SUVA.S3' => ['Separare tutte le fonti di energia: elettrica, pneumatica, idraulica, gravità e molle, termica.', 'Isolate every energy source: electrical, pneumatic, hydraulic, gravity and springs, thermal.', 'Alle Energiequellen trennen: elektrisch, pneumatisch, hydraulisch, Schwerkraft und Federn, thermisch.', 'Séparer toutes les sources d’énergie : électrique, pneumatique, hydraulique, gravité et ressorts, thermique.'],
            'EAM.TPL.LOTO_CH_SUVA.S4' => ['Bloccare ogni punto di separazione con il lucchetto personale e applicare il cartellino.', 'Lock every isolation point with the personal padlock and attach the tag.', 'Jede Trennstelle mit dem persönlichen Vorhängeschloss sichern und das Schild anbringen.', 'Verrouiller chaque point de séparation avec le cadenas personnel et poser l’étiquette.'],
            'EAM.TPL.LOTO_CH_SUVA.S5' => ['Scaricare l’energia residua: pressioni, condensatori, carichi sospesi bloccati.', 'Discharge the residual energy: pressures, capacitors, suspended loads secured.', 'Restenergie abbauen: Drücke, Kondensatoren, hängende Lasten sichern.', 'Décharger l’énergie résiduelle : pressions, condensateurs, charges suspendues calées.'],
            'EAM.TPL.LOTO_CH_SUVA.S6' => ['Verificare l’assenza di energia: tentare l’avviamento dal comando e misurare l’assenza di tensione.', 'Verify the absence of energy: try to start from the control and measure that no voltage is present.', 'Energiefreiheit prüfen: Startversuch am Bedienelement und Spannungsfreiheit messen.', 'Vérifier l’absence d’énergie : tenter le démarrage à la commande et mesurer l’absence de tension.'],
            'EAM.TPL.LOTO_CH_SUVA.S7' => ['Proteggere i pericoli adiacenti: parti in tensione vicine, organi in movimento, parti che possono cadere.', 'Protect the adjacent hazards: nearby live parts, moving parts, parts that can fall.', 'Benachbarte Gefahren sichern: spannungsführende Teile, bewegte Teile, herabfallende Teile.', 'Protéger les dangers voisins : parties sous tension proches, organes en mouvement, pièces pouvant tomber.'],
            'EAM.TPL.LOTO_CH_SUVA.S8' => ['Registrare i numeri dei lucchetti e autorizzare l’intervento; i lucchetti li toglie solo chi li ha applicati dopo il controllo finale.', 'Record the padlock numbers and authorise the job; only the person who fitted the locks removes them, after the final check.', 'Schlossnummern erfassen und Arbeit freigeben; die Schlösser entfernt nur, wer sie angebracht hat, nach der Schlusskontrolle.', 'Noter les numéros de cadenas et autoriser l’intervention ; seule la personne qui les a posés les retire, après le contrôle final.'],
            'EAM.TPL.LOTO_IT_DLGS81.TITLE' => ['D.Lgs. 81/08 Art. 71 e CEI EN 50110: messa fuori servizio e blocco (LOTO)', 'D.Lgs. 81/08 Art. 71 and CEI EN 50110: shutdown and lockout (LOTO)', 'D.Lgs. 81/08 Art. 71 und CEI EN 50110: Ausserbetriebnahme und Sperrung (LOTO)', 'D.Lgs. 81/08 Art. 71 et CEI EN 50110 : mise hors service et consignation (LOTO)'],
            'EAM.TPL.LOTO_IT_DLGS81.S1' => ['Sezionare completamente l’attrezzatura da tutte le fonti di alimentazione.', 'Disconnect the equipment completely from every supply.', 'Die Einrichtung von allen Versorgungen vollständig trennen.', 'Séparer complètement l’équipement de toutes les alimentations.'],
            'EAM.TPL.LOTO_IT_DLGS81.S2' => ['Bloccare i dispositivi di sezionamento con lucchetto e cartello contro la richiusura.', 'Secure the disconnecting devices with padlock and sign against reconnection.', 'Trenneinrichtungen mit Schloss und Schild gegen Wiedereinschalten sichern.', 'Verrouiller les organes de séparation avec cadenas et pancarte contre le réarmement.'],
            'EAM.TPL.LOTO_IT_DLGS81.S3' => ['Verificare l’assenza di tensione con strumento idoneo.', 'Verify the absence of voltage with a suitable instrument.', 'Spannungsfreiheit mit geeignetem Messgerät feststellen.', 'Vérifier l’absence de tension avec un instrument approprié.'],
            'EAM.TPL.LOTO_IT_DLGS81.S4' => ['Mettere a terra e in cortocircuito dove richiesto dalla procedura.', 'Earth and short-circuit where the procedure requires it.', 'Erden und Kurzschließen, wo das Verfahren es verlangt.', 'Mettre à la terre et en court-circuit lorsque la procédure l’exige.'],
            'EAM.TPL.LOTO_IT_DLGS81.S5' => ['Proteggere o segnalare le parti attive adiacenti e le zone con rischio residuo.', 'Protect or mark the adjacent live parts and the areas with residual risk.', 'Benachbarte aktive Teile und Bereiche mit Restrisiko schützen oder kennzeichnen.', 'Protéger ou signaler les parties actives voisines et les zones à risque résiduel.'],
            'EAM.TPL.LOTO_IT_DLGS81.S6' => ['Scaricare l’energia residua meccanica, idraulica e pneumatica e bloccare i carichi sospesi.', 'Release the residual mechanical, hydraulic and pneumatic energy and secure the suspended loads.', 'Mechanische, hydraulische und pneumatische Restenergie abbauen und hängende Lasten sichern.', 'Décharger l’énergie résiduelle mécanique, hydraulique et pneumatique et caler les charges suspendues.'],
            'EAM.TPL.LOTO_IT_DLGS81.S7' => ['Il preposto autorizza l’intervento (permesso di lavoro) e informa i lavoratori interessati.', 'The supervisor authorises the job (permit to work) and informs the workers concerned.', 'Die aufsichtführende Person gibt die Arbeit frei (Arbeitserlaubnis) und informiert die betroffenen Beschäftigten.', 'Le responsable autorise l’intervention (permis de travail) et informe les travailleurs concernés.'],
            'EAM.TPL.LOTO_IT_DLGS81.S8' => ['Prima del riavvio: utensili rimossi, ripari rimontati, personale a distanza, lucchetti tolti da chi li ha applicati.', 'Before restart: tools removed, guards refitted, people clear, locks removed by the person who fitted them.', 'Vor dem Wiederanlauf: Werkzeuge entfernt, Schutzeinrichtungen montiert, Personen im Abstand, Schlösser von der anbringenden Person entfernt.', 'Avant le redémarrage : outils retirés, protecteurs remontés, personnes à distance, cadenas retirés par qui les a posés.'],
        ];
    }

    /**
     * Statutory inspection checklists (OMacch / EKAS and D.Lgs. 81/08 Allegato VI).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspections(): array
    {
        return [
            'EAM.TPL.INSP_CH_OMACCH.TITLE' => ['OMacch / EKAS: controllo di sicurezza della macchina', 'OMacch / EKAS: machine safety inspection', 'MaschV / EKAS: Sicherheitsprüfung der Maschine', 'OMach / CFST : contrôle de sécurité de la machine'],
            'EAM.TPL.INSP_CH_OMACCH.S1' => ['Marcatura CE e dichiarazione di conformità presenti e coerenti con la macchina.', 'CE marking and declaration of conformity are present and match the machine.', 'CE-Kennzeichnung und Konformitätserklärung sind vorhanden und passen zur Maschine.', 'Marquage CE et déclaration de conformité présents et conformes à la machine.'],
            'EAM.TPL.INSP_CH_OMACCH.S2' => ['Ripari, interblocchi e arresto di emergenza provati e funzionanti.', 'Guards, interlocks and emergency stop tested and working.', 'Schutzeinrichtungen, Verriegelungen und Not-Halt geprüft und funktionstüchtig.', 'Protecteurs, verrouillages et arrêt d’urgence testés et fonctionnels.'],
            'EAM.TPL.INSP_CH_OMACCH.S3' => ['Recipienti a pressione e apparecchi di sollevamento: targhette e verifiche periodiche in corso di validità.', 'Pressure vessels and lifting equipment: plates and periodic inspections are valid.', 'Druckbehälter und Hebezeuge: Schilder und periodische Prüfungen sind gültig.', 'Récipients sous pression et appareils de levage : plaques et contrôles périodiques valides.'],
            'EAM.TPL.INSP_CH_OMACCH.S4' => ['Istruzioni d’uso disponibili nella lingua degli operatori e formazione documentata.', 'Operating instructions available in the language of the operators and training documented.', 'Betriebsanleitung in der Sprache der Bedienenden vorhanden und Schulung dokumentiert.', 'Notice d’utilisation disponible dans la langue des opérateurs et formation documentée.'],
            'EAM.TPL.INSP_CH_OMACCH.S5' => ['Manutenzione eseguita secondo il piano e annotata nel registro.', 'Maintenance carried out according to the plan and recorded in the register.', 'Instandhaltung gemäss Plan durchgeführt und im Register vermerkt.', 'Maintenance réalisée selon le plan et consignée dans le registre.'],
            'EAM.TPL.INSP_CH_OMACCH.S6' => ['Esito firmato dall’ispettore e prossima scadenza fissata.', 'Outcome signed by the inspector and next due date set.', 'Ergebnis vom Inspektor unterzeichnet und nächster Termin festgelegt.', 'Résultat signé par l’inspecteur et prochaine échéance fixée.'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.TITLE' => ['D.Lgs. 81/08 Allegato VI: controllo di macchine e attrezzature di lavoro', 'D.Lgs. 81/08 Annex VI: check of machines and work equipment', 'D.Lgs. 81/08 Anhang VI: Kontrolle von Maschinen und Arbeitsmitteln', 'D.Lgs. 81/08 Annexe VI : contrôle des machines et équipements de travail'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.S1' => ['Marcatura CE e dichiarazione di conformità presenti; libretto d’uso e manutenzione disponibile.', 'CE marking and declaration of conformity present; use and maintenance manual available.', 'CE-Kennzeichnung und Konformitätserklärung vorhanden; Betriebs- und Wartungshandbuch verfügbar.', 'Marquage CE et déclaration de conformité présents ; manuel d’utilisation et d’entretien disponible.'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.S2' => ['Dispositivi di sicurezza (ripari, interblocchi, arresto di emergenza) efficienti.', 'Safety devices (guards, interlocks, emergency stop) in working order.', 'Sicherheitseinrichtungen (Schutzeinrichtungen, Verriegelungen, Not-Halt) funktionsfähig.', 'Dispositifs de sécurité (protecteurs, verrouillages, arrêt d’urgence) en état de marche.'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.S3' => ['Manutenzione eseguita secondo le istruzioni del fabbricante e registrata nel registro di controllo (Art. 71 c. 8).', 'Maintenance carried out per the manufacturer’s instructions and recorded in the control register (Art. 71 par. 8).', 'Wartung nach Herstellerangaben durchgeführt und im Kontrollregister erfasst (Art. 71 Abs. 8).', 'Maintenance effectuée selon les instructions du fabricant et consignée dans le registre de contrôle (art. 71 al. 8).'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.S4' => ['Verifiche periodiche dell’Allegato VII (INAIL, ASL/ARPA o soggetto abilitato) in corso di validità.', 'Periodic verifications of Annex VII (INAIL, ASL/ARPA or qualified body) are valid.', 'Periodische Prüfungen nach Anhang VII (INAIL, ASL/ARPA oder befugte Stelle) sind gültig.', 'Vérifications périodiques de l’annexe VII (INAIL, ASL/ARPA ou organisme habilité) valides.'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.S5' => ['Informazione, formazione e addestramento degli operatori documentati (Art. 73).', 'Information, training and instruction of the operators documented (Art. 73).', 'Unterweisung, Schulung und Einweisung der Bedienenden dokumentiert (Art. 73).', 'Information, formation et entraînement des opérateurs documentés (art. 73).'],
            'EAM.TPL.INSP_IT_ALLEGATO_VI.S6' => ['Beni 4.0 / 5.0: perizia giurata presente e configurazione interconnessa invariata.', 'Industria 4.0 / 5.0 assets: sworn appraisal on file and the interconnected configuration unchanged.', 'Industria-4.0/5.0-Güter: eidesstattliches Gutachten vorhanden und vernetzte Konfiguration unverändert.', 'Biens 4.0 / 5.0 : expertise assermentée au dossier et configuration interconnectée inchangée.'],
        ];
    }
}
